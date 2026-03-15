using AutoMapper;
using BackendApi.Models;
using BackendApi.DTOs;
using Dapper;
using Microsoft.Data.Sqlite;
using System.Data;

namespace BackendApi.Data
{
    public class LockerRepository
    {
        private readonly IDbConnection db;
        private readonly IMapper mapper; 

        public LockerRepository(IDbConnection db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<LockerDTO>> GetAllAsync()
        {
            var sql = "SELECT * FROM Lockers";
            var lockers = await this.db.QueryAsync<Locker>(sql);
            return this.mapper.Map<IEnumerable<LockerDTO>>(lockers);
        }

        public async Task<LockerDTO?> GetByIdAsync(int id)
        {
            var sql = "SELECT * FROM Lockers WHERE Id = @Id";
            var locker = await this.db.QuerySingleOrDefaultAsync<Locker>(sql, new { Id = id });
            if (locker == null)
            {
                return null;
            }

            return this.mapper.Map<LockerDTO>(locker);

        }

        public async Task<IEnumerable<LockerDTO>> GetByBoxIdAsync(int boxId)
        {
            var sql = "SELECT * FROM Lockers WHERE BoxId = @BoxId";
            var lockers = await this.db.QueryAsync<Locker>(sql, new { BoxId = boxId });
            return this.mapper.Map<IEnumerable<LockerDTO>>(lockers);
        }

        public async Task<LockerDTO?> CreateAsync(LockerCreateDTO lockerCreateDTO)
        {
            var boxExists = await this.db.ExecuteScalarAsync<bool>(
                "SELECT COUNT(1) FROM Boxes WHERE Id = @BoxId",
                new { lockerCreateDTO.BoxId });

            if (!boxExists)
            {
                return null; 
            }

            var locker = this.mapper.Map<Locker>(lockerCreateDTO);

            var sql = @"INSERT INTO Lockers (BoxId, State)
                VALUES (@BoxId, @State);
                SELECT last_insert_rowid();";

            var newLockerId = await this.db.ExecuteScalarAsync<int>(sql, locker);
            locker.Id = newLockerId;

            await InsertStateHistoryAsync(locker);
            return this.mapper.Map<LockerDTO>(locker);
            

        }


        public async Task<int> UpdateAsync(Locker locker)
        {
            var existingLocker = await this.db.QuerySingleOrDefaultAsync<Locker>(
                "SELECT * FROM Lockers WHERE Id = @Id", new { locker.Id });

            if (existingLocker == null)
            {
                return 1;
            }

            if (existingLocker.State != LockerState.Empty && existingLocker.State != LockerState.Faulty)
            {
                return 2;
            }

            var existingBox = await this.db.QuerySingleOrDefaultAsync<Locker>(
            "SELECT COUNT(1) FROM Boxes WHERE Id = @BoxId", new { locker.BoxId });

            if (existingBox == null)
            {
                return 3;
            }

            var sql = @"UPDATE Lockers SET BoxId = @BoxId, State = @State WHERE Id = @Id";
            await this.db.ExecuteAsync(sql, locker);

            await InsertStateHistoryAsync(locker);

            return 0;
        }



        public async Task<int> ForceUpdateAsync(Locker locker)
        {
            var sql = @"UPDATE Lockers SET BoxId = @BoxId, State = @State WHERE Id = @Id";
            await InsertStateHistoryAsync(locker);
            return await this.db.ExecuteAsync(sql, locker);
        }

        public async Task<int> DeleteAsync(int id)
        {
            var existing = await this.db.QuerySingleOrDefaultAsync<Locker>(
                "SELECT * FROM Lockers WHERE Id = @Id", new { Id = id });

            if (existing == null)
            {
                return 0;
            }

            var hasShipments = await this.db.QuerySingleOrDefaultAsync<int>(
                "SELECT COUNT(*) FROM Shipments WHERE LockerId = @Id", new { Id = id });

            if (hasShipments > 0)
            {
                return -1;
            }

            var hasHistory = await this.db.QuerySingleOrDefaultAsync<int>(
            "SELECT COUNT(*) FROM LockerStateHistory WHERE LockerId = @Id", new { Id = id });

            if (hasHistory > 0)
            {
                return -2;
            }

            var deleteLockerSql = "DELETE FROM Lockers WHERE LockerId = @Id";
            return await this.db.ExecuteAsync(deleteLockerSql, new { Id = id });
        }


        private async Task InsertStateHistoryAsync(Locker locker)
        {
            var sql = @"INSERT INTO LockerStateHistory (LockerId, State, ChangedAt)
                        VALUES (@LockerId, @State, @ChangedAt)";
            await this.db.ExecuteAsync(sql, new
            {
                LockerId = locker.Id,
                State = locker.State,
                ChangedAt = DateTime.UtcNow
            });
        }

        public async Task<IEnumerable<LockerStateHistory>> GetStateHistoryAsync(int lockerId)
        {
            var sql = @"SELECT * FROM LockerStateHistory WHERE LockerId = @LockerId ORDER BY ChangedAt DESC";
            return await this.db.QueryAsync<LockerStateHistory>(sql, new { LockerId = lockerId });
        }

    }
}
