<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="EditClass.aspx.cs" Inherits="gym.EditClass" %>

<!DOCTYPE html>
<html>
<head runat="server">
    <title>Edit Class</title>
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
        .field {
            margin: 10px 0;
        }
        .field label {
            display: block;
            font-weight: bold;
            margin-bottom: 5px;
        }
        .field input, .field select {
            width: 100%;
            padding: 8px;
            box-sizing: border-box;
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
            <a href="AdminClasses.aspx">Manage Classes</a>
            <a href="AddClass.aspx">Add Class</a>
            <a href="Logout.aspx">Logout</a>
        </div>
        <div class="container">
            <div class="box">
                <h2>Edit Class</h2>
                <div class="field">
                    <label>Class Name</label>
                    <asp:TextBox ID="txtClassName" runat="server"></asp:TextBox>
                </div>
                <div class="field">
                    <label>Date</label>
                    <asp:TextBox ID="txtClassDate" runat="server" TextMode="Date"></asp:TextBox>
                </div>
                <div class="field">
                    <label>Time</label>
                    <asp:TextBox ID="txtClassTime" runat="server" TextMode="Time"></asp:TextBox>
                </div>
                <div class="field">
                    <label>Capacity</label>
                    <asp:TextBox ID="txtCapacity" runat="server" TextMode="Number"></asp:TextBox>
                </div>
                <div class="field">
                    <label>Trainer</label>
                    <asp:DropDownList ID="ddlTrainer" runat="server"></asp:DropDownList>
                </div>
                <asp:Button ID="btnSave" runat="server" Text="Save Changes" CssClass="btn" OnClick="btnSave_Click" />
                <asp:Label ID="lblMessage" runat="server" CssClass="message"></asp:Label>
            </div>
        </div>
    </form>
</body>
</html>
