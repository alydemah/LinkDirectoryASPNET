<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Install.aspx.cs" Inherits="LinkDirectory.InstallPage" %>
<!DOCTYPE html PUBLIC "-//W3C//DTD XHTML 1.0 Strict//EN" "http://www.w3.org/TR/xhtml1/DTD/xhtml1-strict.dtd">
<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Install - Link Directory</title>
    <style type="text/css">
        body { font-family: Arial, sans-serif; padding: 40px; background: #f0f0f0; }
        .container { max-width: 600px; margin: 0 auto; background: #fff; padding: 30px; border: 1px solid #ccc; }
        h1 { color: #333; margin-top: 0; }
        .success { color: green; }
        .error { color: red; }
        .btn { padding: 10px 20px; background: #0067E6; color: #fff; border: none; cursor: pointer; font-size: 14px; }
        .btn:hover { background: #0050b3; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
    <div class="container">
        <h1>Link Directory - Install</h1>
        <p>This will create the database tables and seed all categories.</p>
        <p><strong>Warning:</strong> Only run this once on a fresh install!</p>
        <br />
        <asp:Button ID="btnInstall" runat="server" Text="Install Now" CssClass="btn" OnClick="btnInstall_Click" />
        <br /><br />
        <asp:Label ID="lblStatus" runat="server" />
    </div>
    </form>
</body>
</html>
