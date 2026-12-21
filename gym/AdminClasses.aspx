<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="AdminClasses.aspx.cs" Inherits="gym.AdminClasses" %>

<!DOCTYPE html>
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Manage Classes</title>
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
            width: 900px;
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
        .btn {
            padding: 6px 14px;
            background-color: #333;
            color: white;
            border: none;
            border-radius: 4px;
            cursor: pointer;
            text-decoration: none;
        }
        .btn-delete {
            background-color: #b33;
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
                <h2>Manage Classes</h2>
                <asp:GridView ID="gvClasses" runat="server" AutoGenerateColumns="false"
                    DataKeyNames="ClassID" OnRowCommand="gvClasses_RowCommand" GridLines="None">
                    <Columns>
                        <asp:BoundField DataField="ClassName" HeaderText="Class Name" />
                        <asp:BoundField DataField="FullName" HeaderText="Trainer" />
                        <asp:BoundField DataField="ClassDate" HeaderText="Date" DataFormatString="{0:d}" />
                        <asp:BoundField DataField="ClassTime" HeaderText="Time" />
                        <asp:BoundField DataField="Capacity" HeaderText="Capacity" />
                        <asp:TemplateField HeaderText="Actions">
                            <ItemTemplate>
                                <a class="btn" href='EditClass.aspx?ClassID=<%# Eval("ClassID") %>'>Edit</a>
                                <asp:Button ID="btnDelete" runat="server" Text="Delete" CssClass="btn btn-delete"
                                    CommandName="DeleteClass" CommandArgument='<%# Eval("ClassID") %>' />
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
