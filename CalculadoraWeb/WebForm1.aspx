<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="WebForm1.aspx.cs" Inherits="CalculadoraWeb.WebForm1" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
<meta http-equiv="Content-Type" content="text/html; charset=utf-8"/>
    <link href="CSS/StyleSheetPrincipal.css" rel="stylesheet" />
    <script src="https://code.jquery.com/jquery-3.7.1.min.js"></script>
    <script src="JavaScript/JS_blinckmet.js"></script>
    <title>Calculadora °_°</title>
</head>
<body>
    <form id="form1" runat="server">
        <br />
        <br />
        <div>
            <div class="container">
  <div class="calc-body">
    <div class="calc-screen">
        <div class="calc-operation">
            <asp:Literal ID="litOperacion" runat="server"></asp:Literal>
        </div>
        <div class="calc-typed">
            <asp:Literal ID="litResultado" runat="server"></asp:Literal>
            <span class="blink-me">_</span>
        </div>
    </div>
    <div class="calc-button-row">
        <asp:Button ID="Bc" runat="server" Text="C" class="button c" OnClick="Bc_Click" />
        <asp:Button ID="Bpow" runat="server" Text="^" class="button l" OnClick="Bpow_Click" />
        <asp:Button ID="Braiz" runat="server" Text="√" class="button l" OnClick="Braiz_Click" />
        <asp:Button ID="Bdiv" runat="server" Text="/" class="button l" OnClick="Bdiv_Click" />
    </div>
    <div class="calc-button-row">
        <asp:Button ID="B7" runat="server" Text="7" class="button" OnClick="B7_Click" />
        <asp:Button ID="B8" runat="server" Text="8" class="button" OnClick="B8_Click" />
        <asp:Button ID="B9" runat="server" Text="9" class="button" OnClick="B9_Click" />
        <asp:Button ID="Bx" runat="server" Text="x" class="button l" OnClick="Bx_Click" />
    </div>
    <div class="calc-button-row">
        <asp:Button ID="B4" runat="server" Text="4" class="button" OnClick="B4_Click" />
        <asp:Button ID="B5" runat="server" Text="5" class="button" OnClick="B5_Click" />
        <asp:Button ID="B6" runat="server" Text="6" class="button" OnClick="B6_Click" />
        <asp:Button ID="Bmenos" runat="server" Text="-" class="button l" OnClick="Bmenos_Click" />
    </div>
    <div class="calc-button-row">
        <asp:Button ID="B1" runat="server" Text="1" class="button" OnClick="B1_Click" />
        <asp:Button ID="B2" runat="server" Text="2" class="button" OnClick="B2_Click" />
        <asp:Button ID="B3" runat="server" Text="3" class="button" OnClick="B3_Click" />
        <asp:Button ID="Bsuma" runat="server" Text="+" class="button l" OnClick="Bsuma_Click" />
    </div>
    <div class="calc-button-row">
        <asp:Button ID="BFa" runat="server" Text="Fa" class="button l" OnClick="BFa_Click" />
        <asp:Button ID="B0" runat="server" Text="0" class="button" OnClick="B0_Click" />
        <asp:Button ID="BFi" runat="server" Text="Fi" class="button l" OnClick="BFi_Click" />
        <asp:Button ID="Bigual" runat="server" Text="=" class="button l" OnClick="Bigual_Click" />
      </div>
    </div>
  </div>
        </div>
    </form>
</body>
</html>
