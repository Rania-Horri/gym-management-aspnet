<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="BookClass.aspx.cs" Inherits="gym.BookClass" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Book Class</title>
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
        }
        .navbar a {
            color: white;
            text-decoration: none;
            margin-right: 20px;
            font-weight: bold;
        }
        .container {
            width: 500px;
            margin: 60px auto;
        }
        .box {
            background: white;
            padding: 30px;
            border-radius: 8px;
            box-shadow: 0px 0px 10px #aaa;
        }
        .box h2 {
            margin-top: 0;
        }
        .info {
            margin: 10px 0;
            font-size: 17px;
        }
        .btn {
            width: 100%;
            padding: 10px;
            background-color: #333;
            color: white;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            margin-top: 20px;
        }
        .btn:hover {
            background-color: #555;
        }
        .message {
            margin-top: 15px;
            font-weight: bold;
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
            <div class="box">
                <h2>Book Class</h2>
                <div class="info">
                    <b>Class:</b>
                    <asp:Label ID="lblClassName" runat="server"></asp:Label>
                </div>
                <div class="info">
                    <b>Trainer:</b>
                    <asp:Label ID="lblTrainer" runat="server"></asp:Label>
                </div>
                <div class="info">
                    <b>Date:</b>
                    <asp:Label ID="lblDate" runat="server"></asp:Label>
                </div>
                <div class="info">
                    <b>Time:</b>
                    <asp:Label ID="lblTime" runat="server"></asp:Label>
                </div>
                <div class="info">
                    <b>Capacity:</b>
                    <asp:Label ID="lblCapacity" runat="server"></asp:Label>
                </div>
                <asp:Button ID="btnBook" runat="server" Text="Confirm Booking" CssClass="btn" OnClick="btnBook_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>