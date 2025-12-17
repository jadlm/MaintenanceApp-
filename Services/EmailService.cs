using System.Net;
using System.Net.Mail;

namespace MaintenanceApp.Services
{
    public class EmailService
    {
        private readonly string _smtpServer;
        private readonly int _smtpPort;
        private readonly string _smtpUsername;
        private readonly string _smtpPassword;
        private readonly bool _enableSsl;

        public EmailService(string smtpServer = "smtp.gmail.com", int smtpPort = 587, 
            string smtpUsername = "", string smtpPassword = "", bool enableSsl = true)
        {
            _smtpServer = smtpServer;
            _smtpPort = smtpPort;
            _smtpUsername = smtpUsername;
            _smtpPassword = smtpPassword;
            _enableSsl = enableSsl;
        }

        public (bool Success, string? ErrorMessage) SendEmail(string to, string subject, string body, bool isHtml = true)
        {
            try
            {
                if (string.IsNullOrWhiteSpace(_smtpUsername) || string.IsNullOrWhiteSpace(_smtpPassword))
                {
                    return (false, "Configuration SMTP incomplète. Veuillez configurer les identifiants SMTP.");
                }

                using var client = new SmtpClient(_smtpServer, _smtpPort)
                {
                    Credentials = new NetworkCredential(_smtpUsername, _smtpPassword),
                    EnableSsl = _enableSsl
                };

                using var message = new MailMessage(_smtpUsername, to, subject, body)
                {
                    IsBodyHtml = isHtml
                };

                client.Send(message);
                return (true, null);
            }
            catch (Exception ex)
            {
                return (false, $"Erreur lors de l'envoi de l'email : {ex.Message}");
            }
        }

        public (bool Success, string? ErrorMessage) SendMaintenanceNotification(string to, string technicienNom, 
            string equipementNom, DateTime dateMaintenance, string typeMaintenance)
        {
            var subject = "Notification de Maintenance Planifiée";
            var body = $@"
                <html>
                <body>
                    <h2>Notification de Maintenance</h2>
                    <p>Bonjour,</p>
                    <p>Une nouvelle maintenance a été planifiée :</p>
                    <ul>
                        <li><strong>Équipement :</strong> {equipementNom}</li>
                        <li><strong>Technicien :</strong> {technicienNom}</li>
                        <li><strong>Type :</strong> {typeMaintenance}</li>
                        <li><strong>Date :</strong> {dateMaintenance:dd/MM/yyyy HH:mm}</li>
                    </ul>
                    <p>Cordialement,<br/>Système de Gestion de Maintenance</p>
                </body>
                </html>";

            return SendEmail(to, subject, body);
        }

        public (bool Success, string? ErrorMessage) SendMaintenanceCompleted(string to, string equipementNom, 
            decimal? cout, DateTime dateFin)
        {
            var subject = "Maintenance Terminée";
            var body = $@"
                <html>
                <body>
                    <h2>Maintenance Terminée</h2>
                    <p>Bonjour,</p>
                    <p>La maintenance suivante a été terminée :</p>
                    <ul>
                        <li><strong>Équipement :</strong> {equipementNom}</li>
                        <li><strong>Date de fin :</strong> {dateFin:dd/MM/yyyy HH:mm}</li>
                        <li><strong>Coût :</strong> {cout?.ToString("C") ?? "N/A"}</li>
                    </ul>
                    <p>Cordialement,<br/>Système de Gestion de Maintenance</p>
                </body>
                </html>";

            return SendEmail(to, subject, body);
        }
    }
}
