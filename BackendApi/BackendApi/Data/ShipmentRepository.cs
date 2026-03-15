using AutoMapper;
using BackendApi.DTOs;
using BackendApi.Models;
using Dapper;
using System.Data;

namespace BackendApi.Data
{
    public class ShipmentRepository
    {
        private readonly IDbConnection db;
        private readonly LockerRepository lockerRepository;
        private readonly IMapper mapper;

        public ShipmentRepository(IDbConnection db, LockerRepository lockerRepository, IMapper mapper)
        {
            this.db = db;
            this.lockerRepository = lockerRepository;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<Shipment>> GetAllAsync()
        {
            return await this.db.QueryAsync<Shipment>("SELECT * FROM Shipments");
        }

        public async Task<Shipment?> GetByIdAsync(int id)
        {
            return await this.db.QuerySingleOrDefaultAsync<Shipment>(
                "SELECT * FROM Shipments WHERE Id = @Id", new { Id = id });
        }

        public async Task<int> CreateAsync(Shipment shipment)
        {
            shipment.InsertedAt = DateTime.UtcNow;

            var lockerDTO = await this.lockerRepository.GetByIdAsync(shipment.LockerId);

            if (lockerDTO == null)
            {
                return -1; 
            }

            if (lockerDTO.State != LockerState.Empty)
            {
                return -2;
            }

            var sql = @"
                INSERT INTO Shipments (LockerId, CustomerEmail, InsertedAt, PickedUpAt, Type, Price)
                VALUES (@LockerId, @CustomerEmail, @InsertedAt, @PickedUpAt, @Type, @Price);
                SELECT last_insert_rowid();";

            var id = await this.db.ExecuteScalarAsync<int>(sql, shipment);

            var locker = this.mapper.Map<Locker>(lockerDTO);
            locker.State = LockerState.ToPickUp;
            await this.lockerRepository.UpdateAsync(locker);

            return id; 
        }


        public async Task<int> UpdateAsync(Shipment shipment)
        {
            var sql = @"UPDATE Shipments 
                        SET LockerId = @LockerId, 
                            CustomerEmail = @CustomerEmail, 
                            Type = @Type, 
                            Price = @Price, 
                            PickedUpAt = @PickedUpAt
                        WHERE Id = @Id";

            return await this.db.ExecuteAsync(sql, shipment);
        }

        public async Task<int> MarkAsPickedUpAsync(int id)
        {
            var shipment = await this.GetByIdAsync(id);

            if (shipment == null)
            {
                return -1; 
            }

            if (shipment.PickedUpAt != null)
            {
                return -2; 
            }

            shipment.PickedUpAt = DateTime.UtcNow;

            var sql = "UPDATE Shipments SET PickedUpAt = @PickedUpAt WHERE Id = @Id";
            var result = await this.db.ExecuteAsync(sql, shipment);

            var lockerDTO = await this.lockerRepository.GetByIdAsync(shipment.LockerId);

            if (lockerDTO != null)
            {
                var locker = this.mapper.Map<Locker>(lockerDTO);

                if(locker.State != LockerState.Faulty)
                {
                    locker.State = LockerState.Empty;
                }

                await this.lockerRepository.ForceUpdateAsync(locker);
            }

            return result;
        }

        public async Task<int> DeleteAsync(int id)
        {
            var shipment = await this.GetByIdAsync(id);

            if (shipment == null)
            {
                return 0;
            }

            if (shipment.PickedUpAt != null)
            {
                return -1;
            }


            return await this.db.ExecuteAsync("DELETE FROM Shipments WHERE Id = @Id", new { Id = id });
        }

        public async Task<IEnumerable<LockerShipmentStatsDTO>> GetShipmentStatsLastMonthAsync()
        {
            var sql = @"
                SELECT 
                    LockerId,
                    COUNT(CASE WHEN Type = 1 AND InsertedAt >= date('now', '-1 month') THEN 1 END) AS SentCount,
                    COUNT(CASE WHEN PickedUpAt IS NOT NULL AND PickedUpAt >= date('now', '-1 month') THEN 1 END) AS PickedUpCount
                FROM Shipments
                GROUP BY LockerId;";

            return await this.db.QueryAsync<LockerShipmentStatsDTO>(sql);
        }
    }
}
