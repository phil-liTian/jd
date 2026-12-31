<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="Mc.MPUserIdentity.OAuthService.OApi.Test.General.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <asp:Label ID="lbl_Dname" runat="server" Text="Label">开发者姓名：</asp:Label>
        <asp:TextBox ID="txt_Dname" runat="server"></asp:TextBox><br />
        <asp:Label ID="lbl_Wname" runat="server" Text="Label">应用名称：</asp:Label>
        <asp:TextBox ID="txt_Wname" runat="server"></asp:TextBox><br />
        <asp:Label ID="Label1" runat="server" Text="Label">作用域：</asp:Label>
        <asp:TextBox ID="txt_Scope" runat="server"></asp:TextBox><br />
        <asp:Button ID="Button1" runat="server" Text="保存" OnClick="Button1_Click" /><br />
        <asp:Label ID="lbl_msg" runat="server" Text=""></asp:Label>
    </div>
    </form>
</body>
</html>
