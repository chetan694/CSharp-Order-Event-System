using OrderApp;
using OrderApp.Services;

// Create services
EmailService emailService = new EmailService();
SMSService smsService = new SMSService();
LoggerService loggerService = new LoggerService();

// Create processor
OrderProcessor processor = new OrderProcessor();

// Subscribe all services to the event
processor.OnOrderPlaced += emailService.SendEmail;
processor.OnOrderPlaced += smsService.SendSMS;
processor.OnOrderPlaced += loggerService.LogOrder;

// Place first order - all three services notified
Console.WriteLine("--- Placing Order 101 ---");
Order order1 = new Order(101, "Chetan Khajuria", 1500.00);
processor.PlaceOrder(order1);

Console.WriteLine();

// Unsubscribe SMS service
processor.OnOrderPlaced -= smsService.SendSMS;

// Place second order - SMS will not be sent
Console.WriteLine("--- Placing Order 102 (SMS unsubscribed) ---");
Order order2 = new Order(102, "Chetan Khajuria", 2500.00);
processor.PlaceOrder(order2);

Console.WriteLine();

// Re-subscribe SMS service
processor.OnOrderPlaced += smsService.SendSMS;

// Place third order - all services active again
Console.WriteLine("--- Placing Order 103 (SMS re-subscribed) ---");
Order order3 = new Order(103, "Chetan Khajuria", 3200.00);
processor.PlaceOrder(order3);