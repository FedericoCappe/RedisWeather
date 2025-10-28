using StackExchange.Redis;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace DAL
{
    public class WheatherForecastRedisRepo : IWheatherForecastedisRepo
    {
        private readonly StackExchange.Redis.IDatabase db;
        private readonly ConnectionMultiplexer redis;
        public WheatherForecastRedisRepo(string ConnectionString)
        {
            redis = StackExchange.Redis.ConnectionMultiplexer.Connect(ConnectionString);
            db = redis.GetDatabase();
        }
        public Task<IEnumerable<WeatherForecast>> GetWeatherForecastAsync(string location)
        {
            var server = redis.GetServer(redis.GetEndPoints().First());
            var chiavi = server.Keys(pattern: $"forecasts:{location}:*");

            return Task.FromResult(chiavi.Select(key => new WeatherForecast
            {
                Date = EstraiData(key),
                TemperatureC = (int)db.StringGet($"{key}")
            }));
        }
        private DateOnly EstraiData(string key)
        {
            var parti = key.ToString().Split(':');
            return DateOnly.FromDateTime(DateTime.Parse(parti[2]));
        }
    }
}

   
