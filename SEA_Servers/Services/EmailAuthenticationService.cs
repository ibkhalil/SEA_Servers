using MailKit.Net.Imap;
using System;
using System.Threading.Tasks;

public class EmailAuthenticationService
{
    public async Task<bool> ValidateEmailCredentialsAsync(string email, string password)
    {
        try
        {
            var emailDomain = email.Split('@')[1].ToLower();
            string imapServer;
            int imapPort = 993;

            // Configure IMAP settings for different providers
            if (emailDomain.Contains("outlook.com") ||
                emailDomain.Contains("hotmail.com") ||
                emailDomain.Contains("live.com"))
            {
                imapServer = "outlook.office365.com";
            }
            else if (emailDomain.Contains("gmail.com"))
            {
                imapServer = "imap.gmail.com";
            }
            else
            {
                // For corporate email, you might need custom configuration
                // This would require additional setup
                throw new NotSupportedException($"Email domain {emailDomain} configuration needed");
            }

            using var client = new ImapClient();

            // Connect with SSL
            await client.ConnectAsync(imapServer, imapPort, true);

            // Authenticate
            await client.AuthenticateAsync(email, password);

            // Disconnect
            await client.DisconnectAsync(true);

            return true;
        }
        catch (Exception)
        {
            return false;
        }
    }
}