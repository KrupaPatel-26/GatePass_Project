using System;
using Twilio;
using Twilio.Rest.Api.V2010.Account;
using Twilio.Types;
using Microsoft.Extensions.Configuration;

namespace GatePass.Services
{
    public class SNSService
    {
        private readonly string _accountSid;
        private readonly string _authToken;
        private readonly string _twilioPhoneNumber;

        public SNSService(IConfiguration configuration)
        {
            _accountSid = configuration["Twilio:AccountSid"];
            _authToken = configuration["Twilio:AuthToken"];
            _twilioPhoneNumber = configuration["Twilio:PhoneNumber"];

            TwilioClient.Init(_accountSid, _authToken);
        }

        public void SendSmsNotification(string recipientPhoneNumber)
        {
            if (string.IsNullOrEmpty(recipientPhoneNumber))
                throw new ArgumentException("Recipient phone number is required.");

            var message = MessageResource.Create(
                to: new PhoneNumber(recipientPhoneNumber),
                from: new PhoneNumber(_twilioPhoneNumber),
                body: "Greetings! Your Employee Pass is ready. Please collect it from the office during office hours."
            );

            Console.WriteLine($"Message sent: {message.Sid}");
        }
    }
}
