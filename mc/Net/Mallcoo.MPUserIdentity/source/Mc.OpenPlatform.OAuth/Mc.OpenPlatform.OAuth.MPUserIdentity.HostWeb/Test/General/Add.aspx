<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Add.aspx.cs" Inherits="Mc.OpenPlatform.OAuth.MPUserIdentity.HostWeb.Test.General.Add" %>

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
        <asp:Label ID="lbl_Scope" runat="server" Text="Label">作用域：</asp:Label>
        <asp:TextBox ID="txt_Scope" runat="server"></asp:TextBox><br />
        <asp:Label ID="lbl_Site" runat="server" Text="Label">站点：</asp:Label>
        <asp:DropDownList ID="ddl_Site" runat="server">
            <asp:ListItem Value="1">CMS后台</asp:ListItem>
            <asp:ListItem Value="2">Lapp前端</asp:ListItem>
        </asp:DropDownList><br />
        <asp:Button ID="btn_Save" runat="server" Text="保存" OnClick="btn_Save_Click" /><br />
        <asp:Label ID="lbl_msg" runat="server" Text=""></asp:Label>
    </div>
    </form>
</body>
</html>
