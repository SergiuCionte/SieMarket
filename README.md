# SieMarket

SieMarket is a C# console application that simulates an online electronics store order management system.

The application models customers placing orders that contain one or more items, each with a product name, quantity, and unit price. Orders over 500 EUR automatically receive a 10% discount on the total.

The project includes a class for order items storing the product name, quantity and unit price, and an order class that groups items under a customer name and calculates the final price after applying the discount rule when applicable.

It also provides a service that finds the customer who has spent the most money across all their orders, and identifies the most popular products ranked by total quantity sold.
