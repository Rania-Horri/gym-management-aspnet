<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Home.aspx.cs" Inherits="gym.Home" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Gym Management - Home</title>
    <meta name="viewport" content="width=device-width, initial-scale=1">
    <style>
        body {
            font-family: Arial;
            background-color: #f4f4f4;
            margin: 0;
        }
        .navbar {
            background-color: #333;
            padding: 15px;
            color: white;
        }
        .navbar a {
            color: white;
            text-decoration: none;
            margin-right: 20px;
            font-weight: bold;
        }
        .navbar a:hover {
            color: #ddd;
        }
        .container {
            width: 80%;
            margin: 40px auto;
        }
        .welcome-box {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0px 0px 10px #aaa;
        }
        .welcome-box h2 {
            margin-top: 0;
        }
        .card-container {
            margin-top: 30px;
            display: flex;
            gap: 20px;
            flex-wrap: wrap;
        }
        .card {
            flex: 1;
            min-width: 220px;
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0px 0px 8px #bbb;
        }
        .card h3 {
            margin-top: 0;
        }
        .btn {
            display: inline-block;
            margin-top: 10px;
            padding: 10px 15px;
            background-color: #333;
            color: white;
            text-decoration: none;
            border-radius: 4px;
        }
        .btn:hover {
            background-color: #555;
        }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="navbar">
            <a href="Home.aspx">Home</a>
            <a href="Classes.aspx">Classes</a>
            <a href="MyBookings.aspx">My Bookings</a>
            <a href="Logout.aspx">Logout</a>
        </div>
        <div class="container">
            <div class="welcome-box">
                <h2>
                    Welcome,
                    <asp:Label ID="lblName" runat="server"></asp:Label>
                </h2>
                <p>
                    Welcome to the Gym Management System.
                    You can browse classes, book sessions,
                    and manage your memberships.
                </p>
            </div>
            <div class="card-container">
                <div class="card">
                    <h3>View Classes</h3>
                    <p>Browse all available fitness classes.</p>
                    <a href="Classes.aspx" class="btn">View Classes</a>
                </div>
                <div class="card">
                    <h3>My Bookings</h3>
                    <p> View your booked classes and schedule.</p>
                    <a href="MyBookings.aspx" class="btn">My Bookings</a>
                </div>
            </div>
        </div>
    </form>
</body>
</html>