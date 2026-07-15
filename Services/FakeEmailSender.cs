using System;
using System.Collections.Generic;
using System.Linq;
using System.Threading.Tasks;
using exam10.Interfaces;

namespace exam10.Services;
    public class FakeEmailSender : IEmailSender
    {
        public Task SendEmailAsync(string email, string subject, string message)
        {
            Console.WriteLine("=================================");
            Console.WriteLine("FAKE EMAIL");
            Console.WriteLine($"To      : {email}");
            Console.WriteLine($"Subject : {subject}");
            Console.WriteLine($"Message : {message}");
            Console.WriteLine("=================================");

            return Task.CompletedTask;
        }
}