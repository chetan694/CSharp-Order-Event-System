using OrderApp;
using OrderApp.Services;


EmailService emailService = new EmailService();
SMSService smsService = new SMSService();
LoggerService loggerService = new LoggerService();

OrderProcessor processor = new OrderProcessor();

processor.OnOrderPlaced += emailService.SendEmail;
processor.OnOrderPlaced += smsService.SendSMS;
processor.OnOrderPlaced += loggerService.LogOrder;

Console.WriteLine("--- Placing Order 101 ---");
Order order1 = new Order(101, "Chetan Khajuria", 1500.00);
processor.PlaceOrder(order1);

Console.WriteLine();

processor.OnOrderPlaced -= smsService.SendSMS;

Console.WriteLine("--- Placing Order 102 (SMS unsubscribed) ---");
Order order2 = new Order(102, "Chetan Khajuria", 2500.00);
processor.PlaceOrder(order2);

Console.WriteLine();

processor.OnOrderPlaced += smsService.SendSMS;

Console.WriteLine("--- Placing Order 103 (SMS re-subscribed) ---");
Order order3 = new Order(103, "Chetan Khajuria", 3200.00);
processor.PlaceOrder(order3);