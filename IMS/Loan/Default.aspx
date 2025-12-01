<%@ Page Language="C#" AutoEventWireup="true" CodeBehind="Default.aspx.cs" Inherits="IMS.Loan.Default" %>

<!DOCTYPE html>

<html xmlns="http://www.w3.org/1999/xhtml">
<head runat="server">
    <title>Personal Information Form</title>
    <style>
        .form-container { max-width: 800px; margin: 20px auto; padding: 20px; }
        .form-group { margin-bottom: 15px; }
        .form-group label { display: inline-block; width: 200px; }
        .form-group input, .form-group select { width: 300px; padding: 5px; }
    </style>
</head>
<body>
    <form id="form1" runat="server">
        <div class="form-container">
            <h2>Personal Information</h2>
            
            <div class="form-group">
                <label>Mother's Name:</label>
                <asp:TextBox ID="txtMothersName" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Personal Email:</label>
                <asp:TextBox ID="txtPersonalEmail" runat="server" TextMode="Email"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Official Email:</label>
                <asp:TextBox ID="txtOfficialEmail" runat="server" TextMode="Email"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Amount:</label>
                <asp:TextBox ID="txtAmount" runat="server" TextMode="Number"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Tenure (Years):</label>
                <asp:TextBox ID="txtTenure" runat="server" TextMode="Number"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Total Job Experience:</label>
                <asp:TextBox ID="txtTotalExp" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Present Company Exp:</label>
                <asp:TextBox ID="txtCompanyExp" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Account Number:</label>
                <asp:TextBox ID="txtAccountNumber" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Number of Dependents:</label>
                <asp:TextBox ID="txtDependents" runat="server" TextMode="Number"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Years at Home:</label>
                <asp:TextBox ID="txtYearsAtHome" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Home Landmark:</label>
                <asp:TextBox ID="txtHomeLandmark" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Alternate Contact:</label>
                <asp:TextBox ID="txtAlternateContact" runat="server" TextMode="Phone"></asp:TextBox>
            </div>

            <h3>Spouse Details</h3>
            <div class="form-group">
                <label>Name:</label>
                <asp:TextBox ID="txtSpouseName" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>DOB:</label>
                <asp:TextBox ID="txtSpouseDOB" runat="server" TextMode="Date"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Occupation:</label>
                <asp:TextBox ID="txtSpouseOccupation" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Monthly Salary:</label>
                <asp:TextBox ID="txtSpouseSalary" runat="server" TextMode="Number"></asp:TextBox>
            </div>

            <h3>Company Details</h3>
            <div class="form-group">
                <label>Company Name:</label>
                <asp:TextBox ID="txtCompanyName" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Company Address:</label>
                <asp:TextBox ID="txtCompanyAddress" runat="server" TextMode="MultiLine"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Company Landmark:</label>
                <asp:TextBox ID="txtCompanyLandmark" runat="server"></asp:TextBox>
            </div>

            <h3>References</h3>
            <div class="form-group">
                <label>Reference 1 Name:</label>
                <asp:TextBox ID="txtRef1Name" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Reference 1 Contact:</label>
                <asp:TextBox ID="txtRef1Contact" runat="server" TextMode="Phone"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Reference 1 Address:</label>
                <asp:TextBox ID="txtRef1Address" runat="server" TextMode="MultiLine"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Reference 2 Name:</label>
                <asp:TextBox ID="txtRef2Name" runat="server"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Reference 2 Contact:</label>
                <asp:TextBox ID="txtRef2Contact" runat="server" TextMode="Phone"></asp:TextBox>
            </div>
            
            <div class="form-group">
                <label>Reference 2 Address:</label>
                <asp:TextBox ID="txtRef2Address" runat="server" TextMode="MultiLine"></asp:TextBox>
            </div>

            <asp:Button ID="btnSubmit" runat="server" Text="Submit" OnClick="btnSubmit_Click" />
            <asp:Label ID="lblMessage" runat="server" ForeColor="Green"></asp:Label>
        </div>
    </form>
</body>
</html>
