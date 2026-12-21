<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="MyBookings.aspx.cs" Inherits="gym.MyBookings" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>My Bookings</title>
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
            width: 800px;
            margin: 40px auto;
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
        table {
            width: 100%;
            border-collapse: collapse;
        }
        th {
            background-color: #333;
            color: white;
            padding: 10px;
            text-align: left;
        }
        td {
            padding: 10px;
            border-bottom: 1px solid #ddd;
        }
        .btn-cancel {
            padding: 6px 14px;
            background-color: #b33;
            color: white;
            border: none;
            border-radius: 4px;
            cursor: pointer;
        }
        .btn-cancel:hover {
            background-color: #822;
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
                <h2>My Bookings</h2>
                <asp:GridView ID="gvBookings" runat="server" AutoGenerateColumns="false"
                    DataKeyNames="EnrollmentID" OnRowCommand="gvBookings_RowCommand" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="ClassName" HeaderText="Class Name" />
                        <asp:BoundField DataField="FullName" HeaderText="Trainer" />
                        <asp:BoundField DataField="ClassDate" HeaderText="Date" DataFormatString="{0:d}" />
                        <asp:BoundField DataField="ClassTime" HeaderText="Time" />
                        <asp:TemplateField HeaderText="Action">
                            <ItemTemplate>
                                <asp:Button ID="btnCancel" runat="server" Text="Cancel" CssClass="btn-cancel"
                                    CommandName="CancelBooking" CommandArgument='<%# Eval("EnrollmentID") %>' />
                            </ItemTemplate>
                        </asp:TemplateField>
                    </Columns>
                </asp:GridView>
                <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
