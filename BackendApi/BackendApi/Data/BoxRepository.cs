using BackendApi.Models;
using BackendApi.DTOs;
using Dapper;
using AutoMapper;
using System.Data;

namespace BackendApi.Data
{
    public class BoxRepository
    {
        private readonly IDbConnection db;
        private readonly IMapper mapper;

        public BoxRepository(IDbConnection db, IMapper mapper)
        {
            this.db = db;
            this.mapper = mapper;
        }

        public async Task<IEnumerable<BoxDTO>> GetAllBoxesAsync()
        {
            var sql = "SELECT * FROM Boxes";
            var boxes = await this.db.QueryAsync<Box>(sql);
            return this.mapper.Map<IEnumerable<BoxDTO>>(boxes);
        }

        public async Task<BoxDTO?> GetBoxByIdAsync(int id)
        {
            var sql = "SELECT * FROM Boxes WHERE Id = @Id";
            var box = await this.db.QuerySingleOrDefaultAsync<Box>(sql, new { Id = id });

            if (box == null)
            {
                return null;
            }

            return this.mapper.Map<BoxDTO>(box);

        }

        public async Task<Box> CreateBoxAsync(Box box)
        {
            var sql = @"INSERT INTO Boxes (Name, Latitude, Longitude)
                VALUES (@Name, @Latitude, @Longitude);
                SELECT last_insert_rowid();";

            var newBoxId = await this.db.ExecuteScalarAsync<int>(sql, box);

            box.Id = newBoxId;

            return box;
        }

        public async Task<bool> UpdateBoxAsync(Box box)
        {
            var checkSql = "SELECT COUNT(1) FROM Boxes WHERE Id = @Id";
            var exists = await this.db.ExecuteScalarAsync<int>(checkSql, new { box.Id });

            if (exists == 0)
            {
                return false;
            }

            var sql = @"UPDATE Boxes 
                SET Name = @Name, Latitude = @Latitude, Longitude = @Longitude
                WHERE Id = @Id";

            await this.db.ExecuteAsync(sql, box);
            return true;
        }


        public async Task<bool> DeleteBoxAsync(int id)
        {
            var checkSql = "SELECT COUNT(1) FROM Boxes WHERE Id = @Id";
            var exists = await this.db.ExecuteScalarAsync<int>(checkSql, new { Id = id });

            if (exists == 0)
            {
                return false; 
            }

            var sql = "DELETE FROM Boxes WHERE Id = @Id";
            await this.db.ExecuteAsync(sql, new { Id = id });
            return true; 
        }

    }
}
