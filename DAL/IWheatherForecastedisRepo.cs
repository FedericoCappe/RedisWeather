
namespace DAL
{
    public interface IWheatherForecastedisRepo
    {
        Task<IEnumerable<WeatherForecast>> GetWeatherForecastAsync(string location);
    }
}
