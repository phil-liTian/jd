<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Operation.aspx.cs" Inherits="Mc.OpenPlatform.OAuth.OpenPlatform.HostWeb.Test.Operation" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <title></title>
</head>
<body>
    <form id="form1" runat="server">
    <div>
        <%--<asp:Label ID="lbl_a" runat="server" Text="是否创建开发者账号："></asp:Label>
        <asp:RadioButton ID="rb_true" GroupName="a" runat="server" Text="是" OnCheckedChanged="rb_true_CheckedChanged" />
        <asp:RadioButton ID="rb_false" GroupName="a" Checked="true" runat="server" Text="否" OnCheckedChanged="rb_false_CheckedChanged" /><br />

        <asp:Label ID="lbl_Dname" runat="server" Text="开发者昵称："></asp:Label>
        <asp:TextBox ID="txt_Dname" runat="server"></asp:TextBox><br />--%>

        <asp:Label ID="lbl_AppId" runat="server" Text="AppId："></asp:Label>
        <asp:TextBox ID="txt_AppId" runat="server"></asp:TextBox><br />

        <asp:Label ID="lbl_SiteID" runat="server" Text="站点："></asp:Label>
        <asp:DropDownList ID="ddl_SiteID" runat="server">
            <asp:ListItem Value="1" Text="CMS后台"></asp:ListItem>
            <asp:ListItem Value="2" Text="Lapp前端"></asp:ListItem>
        </asp:DropDownList>
        <br />

        <asp:Label ID="lbl_Name" runat="server" Text="应用名称："></asp:Label>
        <asp:TextBox ID="txt_Name" runat="server"></asp:TextBox><br />

        <asp:Label ID="lbl_Desc" runat="server" Text="应用简介："></asp:Label>
        <asp:TextBox ID="txt_Desc" runat="server"></asp:TextBox><br />

        <asp:Label ID="lbl_PrivateKey" runat="server" Text="私钥："></asp:Label>
        <asp:TextBox ID="txt_PrivateKey" runat="server"></asp:TextBox><br />

        <asp:Label ID="lbl_ScopeList" runat="server" Text="作用域："></asp:Label>
        <asp:TextBox ID="txt_ScopeList" runat="server" TextMode="MultiLine"></asp:TextBox><br />

        <asp:Button ID="btn_Save" runat="server" Text="保存" OnClick="btn_Save_Click" />
    </div>
    </form>
</body>
</html>
