using System;
using System.Collections.Generic;
using System.IO;
using System.Linq;
using System.Text;
using System.Threading.Tasks;
using Terraria.Localization;
using WildWeather.Systems;

namespace WildWeather.Abstracts
{
    public abstract class WeatherEvent : ILoadable
    {
        public static List<WeatherEvent> loadedWeatherEvents = new List<WeatherEvent>();
        public LocalizedText beginAnnouncement;
        public LocalizedText endAnnouncement;

        public T Get<T>() where T : WeatherEvent
        {
            return loadedWeatherEvents.First(x => x.GetType() == typeof(T)) as T;
        }

        public void Load(Mod mod)
        {
            loadedWeatherEvents.Add(this);
            beginAnnouncement = mod.GetLocalization($"WeatherEvents.{GetType().Name}.BeginAnnouncement");
            endAnnouncement = mod.GetLocalization($"WeatherEvents.{GetType().Name}.EndAnnouncement");
        }

        public void Unload()
        {
            loadedWeatherEvents.Remove(this);
        }

        public virtual Color announcementColor => Color.LightGreen;

        public bool Active => WeatherHandler.activeWeathers.Contains(this);

        public void Activate()
        {
            WeatherHandler.activeWeathers.Add(this);
            Main.NewText(beginAnnouncement.Value, announcementColor);
        }

        public void Deactivate()
        {
            WeatherHandler.activeWeathers.Remove(this);
            Main.NewText(endAnnouncement.Value, announcementColor);
        }
        
        /// <summary>
        /// Called every frame when the event is NOT currently active. Call Activate() to activate it.
        /// </summary>
        public virtual void UpdateInactive()
        {

        }

        /// <summary>
        /// Called every frame when the event is currently active. Call Deactivate() to deactivate it.
        /// </summary>
        public virtual void UpdateActive()
        {

        }

        public virtual void NetSend(BinaryWriter writer)
        {

        }

        public virtual void NetReceive(BinaryReader reader)
        {

        }
    }
}
