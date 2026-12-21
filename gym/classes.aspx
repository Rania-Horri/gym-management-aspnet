<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Classes.aspx.cs" Inherits="gym.Classes" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Gym Management - Classes</title>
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
        .navbar a:hover {
            color: #ddd;
        }
        .container {
            width: 90%;
            margin: 40px auto;
        }
        .title-box {
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0px 0px 10px #aaa;
            margin-bottom: 20px;
        }
        .grid-box {
            background: white;
            padding: 20px;
            border-radius: 8px;
            box-shadow: 0px 0px 10px #aaa;
        }
        .gridview {
            width: 100%;
        }
        .btn-book {
            background-color: #333;
            color: white;
            padding: 6px 12px;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }
        .btn-book:hover {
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
            <div class="title-box">
                <h2>Available Gym Classes</h2>
                <p>
                    Browse all available fitness classes and
                    book your spot.
                </p>
            </div>
            <div class="grid-box">
                <asp:GridView ID="gvClasses" runat="server" AutoGenerateColumns="False" CssClass="gridview" CellPadding="10" BorderWidth="1" GridLines="Both">
                    <Columns>
                        <asp:BoundField DataField="ClassName" HeaderText="Class Name" />
                        <asp:BoundField DataField="FullName" HeaderText="Trainer" />
                        <asp:BoundField DataField="ClassDate" HeaderText="Date" />
                        <asp:BoundField DataField="ClassTime" HeaderText="Time" />
                        <asp:BoundField DataField="Capacity" HeaderText="Capacity" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:Button ID="btnBook" runat="server" Text="Book" CssClass="btn-book" PostBackUrl='<%# "BookClass.aspx?ClassID=" + Eval("ClassID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
            </div>
        </div>
    </form>
</body>
</html>