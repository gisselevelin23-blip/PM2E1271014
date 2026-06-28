using PM2E1271014.Models;
using SQLite;
using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.IO;

namespace PM2E1271014.Services
{
    public class DatabaseServices
    {
        private SQLiteAsyncConnection _db;

        private async Task Init()
        {
            if (_db != null) return;

            var dbPath = Path.Combine(FileSystem.AppDataDirectory, "MisSitios.db3");

            _db = new SQLiteAsyncConnection(dbPath, SQLiteOpenFlags.ReadWrite | SQLiteOpenFlags.Create | SQLiteOpenFlags.SharedCache);

            await _db.CreateTableAsync<Sitio>();
        }

        public async Task<int> InsertSitio(Sitio sitio)
        {
            await Init();
            return await _db.InsertAsync(sitio);
        }

        public async Task<List<Sitio>> GetSitios()
        {
            await Init();
            return await _db.Table<Sitio>().ToListAsync();
        }

        public async Task<int> DeleteSitio(Sitio sitio)
        {
            await Init();
            return await _db.DeleteAsync(sitio);
        }
    }
}