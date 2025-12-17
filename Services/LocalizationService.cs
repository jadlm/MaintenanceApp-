using System.Globalization;
using System.Resources;
using System.Threading;

namespace MaintenanceApp.Services
{
    public class LocalizationService
    {
        private ResourceManager _resourceManager;
        private CultureInfo _currentCulture;

        public LocalizationService()
        {
            _resourceManager = new ResourceManager("MaintenanceApp.Resources.Resources", typeof(LocalizationService).Assembly);
            _currentCulture = Thread.CurrentThread.CurrentUICulture;
        }

        public void SetLanguage(string cultureCode)
        {
            try
            {
                _currentCulture = new CultureInfo(cultureCode);
                Thread.CurrentThread.CurrentUICulture = _currentCulture;
                Thread.CurrentThread.CurrentCulture = _currentCulture;
            }
            catch
            {
                _currentCulture = new CultureInfo("fr-FR");
            }
        }

        public string GetString(string key)
        {
            try
            {
                var value = _resourceManager.GetString(key, _currentCulture);
                return value ?? key;
            }
            catch
            {
                return key;
            }
        }

        public CultureInfo CurrentCulture => _currentCulture;
    }
}
