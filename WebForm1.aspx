<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="WebApplication.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title></title>


</head>
<body>
    <form id="form1" runat="server">
        <div>
            Drashti Borad<br />
            <br />
&nbsp;<asp:Label ID="Label1" runat="server" Text="  "></asp:Label>
            <asp:Label ID="Label3" runat="server" Text="Enter Num 1 : "></asp:Label>
            <asp:TextBox ID="Num1Text" runat="server" OnTextChanged="TextBox1_TextChanged"></asp:TextBox>
            <br />
            <asp:Label ID="Label2" runat="server" Text="Enter Num 2 : "></asp:Label><asp:TextBox ID="Num2Text" runat="server"></asp:TextBox>
            <br />
            <asp:Button ID="SUMBTN" runat="server" Text=" sum" OnClick="Button5_Click1" />
            &nbsp;<asp:Label ID="Label4" runat="server" Text="Label"></asp:Label>
            </div>
        <p>
            <asp:Button ID="Print_btn" runat="server" Text="Click Me!!!" ForeColor="Black" OnClick="Print_btn_Click" />
        </p>
    </form>
</body>
</html>
