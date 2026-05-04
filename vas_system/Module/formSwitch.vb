Module formSwitch

    Friend Enum FormName As Integer
        Product = 0
        Stock = 1
        ProductReturn = 2
    End Enum

    'Friend Sub ReloadFormFromSearch(ByVal gotoForm As FormName, ByVal prod As Product)
    '    'Select Case gotoForm
    '    '    Case FormName.Product
    '    '        frmPurchaseOrder.MdiParent = frmMain
    '    '        frmMain.pChild.Controls.Add(frmPurchaseOrder)
    '    '        frmMain.pChild.Tag = frmPurchaseOrder
    '    '        frmPurchaseOrder.LoadProductInfo(prod)
    '    '        frmPurchaseOrder.Show()
    '    '        frmPurchaseOrder.BringToFront()
    '    '    Case FormName.ProductReturn
    '    '        frmReturn.MdiParent = frmMain
    '    '        frmMain.pChild.Controls.Add(frmReturn)
    '    '        frmMain.pChild.Tag = frmReturn
    '    '        frmReturn.LoadProductInfo(prod)
    '    '        frmReturn.Show()
    '    '        frmReturn.BringToFront()
    '    'End Select
    'End Sub
End Module