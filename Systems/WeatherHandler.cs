using System.IO;

namespace WildWeather.Systems
{
    public class WeatherHandler : ModSystem
    {
        public static List<WeatherEvent> activeWeathers = new();


        public override void NetSend(BinaryWriter writer)
        {
            //Send data for active weather
            writer.Write(activeWeathers.Count);
            foreach (WeatherEvent weather in activeWeathers)
            {
                writer.Write(weather.GetType().Name);
                weather.NetSend(writer);
            }
        }

        public override void NetReceive(BinaryReader reader)
        {
            //Recieve data for active weather
            int number = reader.ReadInt32();
            activeWeathers.Clear();
            for (int i = 0; i < number; i++)
            {
                WeatherEvent weather = WeatherEvent.loadedWeatherEvents.Find(x => x.GetType().Name == reader.ReadString());
                activeWeathers.Add(weather);
                weather.NetReceive(reader);
            }
        }

        public override void PostUpdateWorld()
        {
            UpdateWeatherEvents();
        }

        public static void UpdateWeatherEvents()
        {
            foreach (WeatherEvent weather in WeatherEvent.loadedWeatherEvents)
            {
                if (weather.Active)
                {
                    weather.UpdateActive();
                }
                else
                {
                    weather.UpdateInactive();
                }
            }
        }
    }
}
