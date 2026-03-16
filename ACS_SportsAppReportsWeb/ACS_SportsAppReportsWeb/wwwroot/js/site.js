// Write your Javascript code.

/*
Page Methods
*/
function gotoLoginPage() {
    window.location = "/Login/Login";
}

function gotoHomePage() {
    window.location = "/Dashboard/Index";
}

function gotoHelpPage() {
    window.open("/Help/Index", "_WMSHelp");
}

function gotoChangePasswordPage() {
    loadContentPage("/Account/ChangePassword");
}

function gotoMyProfilePage() {
    loadContentPage("/Account/MyProfile");
}


function setPageHeading(heading) {
    $("#pageMainHeadingPortion").text(heading);
    setWindowTitle(heading);
}

function setPageHeadingSub(heading) {
    $("#pageMainHeadingPortionSub").text(heading);
    setWindowTitle(heading);
}

function setWindowTitle(tit) {
    document.title = "We One - " + tit;
}


var initialFocusCtrlID = null;
function setInitialFocusInternal_ToDropDownList() {
    $(document).ready(function () {
        $('#' + initialFocusCtrlID).closest(".k-widget").focus();
    });
}
function setInitialFocusInternal_ToInputCtrls() {
    $(document).ready(function () {
        $('#' + initialFocusCtrlID).parent().find("input:first").focus()
    });
}
function setInitialFocusInternal() {
    $(document).ready(function () {
        ctrl = $('#' + initialFocusCtrlID);
        if (ctrl != null) ctrl.focus();
    });
}

function setInitialFocus(ctrlID) {
    initialFocusCtrlID = ctrlID;

    if ($('#' + initialFocusCtrlID).data("kendoDropDownList") != null)
        setTimeout(setInitialFocusInternal_ToDropDownList, 250);
    else
        if (($('#' + initialFocusCtrlID).data("kendoComboBox") != null) ||
            ($('#' + initialFocusCtrlID).data("kendoNumericTextBox") != null) ||
            ($('#' + initialFocusCtrlID).data("kendoMultiSelect") != null))
            setTimeout(setInitialFocusInternal_ToInputCtrls, 250);
        else
            setTimeout(setInitialFocusInternal, 250);
}

function loadMasterIndexPage(pageName) {
    // showLoadingMask();
    loadContentPage("/MasterPage/Index?pageName=" + pageName);
}

function loadMasterDetailsIndexPage(pageName) {
    // showLoadingMask();
    loadContentPage("/MasterDetailsPage/Index?pageName=" + pageName);
}

function loadVendorMasterDetailsIndexPage(pageName) {
    // showLoadingMask();
    loadContentPage("/VendorMasterDetailsPage/Index?pageName=" + pageName);
}

function LoadIndexPage(controllerName,pageName) {
    // showLoadingMask();
    loadContentPage("/"+controllerName+"/Index?pageName=" + pageName);
}
function loadIndexPage(controllerName) {
    // showLoadingMask();
    loadContentPage("/" + controllerName + "/Index");
}

function loadDefaultPage(url) {
    //alert(url);
    loadContentPage(url);
}

function editRecord(pageName, gridName, recordID, url, additionalData) {
    //storeGridState(pageName, gridName);
    loadContentPage(url + '/' + recordID + "?" + additionalData);
}

function deleteRecord(pageName, gridName, recordID, url, additionalData) {
    debugger;
    if (!showConfirmMessage("Are you sure, you want to delete this record?"))
        return;

    url = url + "?id=" + recordID + "&" + additionalData;
    $.ajax({
        type: "POST",
        url: url,
        contentType: "application/json; charset=utf-8",

        success: function (response) {
            if (response.actionRequired === true) {
                loadContentPage(response.actionURL);
            }
            else {
                $("#" + gridName).data('kendoGrid').dataSource.read();
                //showSuccessMessage("Record Deleted Successsfully");
            }
        },
        failure: function (response) {
            showErrorMessage(response.responseText);
        },
        error: function (response) {
            showErrorMessage(response.responseText);
        }
    });
}

function gridButtonClicked(controllerName, actionName, pageName, valueID) {
    //debugger;

    if (valueID == undefined)
        loadContentPage("/" + controllerName + "/" + actionName + "?pageName=" + pageName);
    else
        loadContentPage("/" + controllerName + "/" + actionName + "/" + valueID + "?pageName=" + pageName);
}
function ParseLoadedForm() {
    //find the available textboxes with maxlength
    $('[data-val-length-max]').each(function (index) {
        var itmID = $(this).attr('id');
        if (itmID != null) {
            var ctrl = document.getElementById(itmID);
            if (ctrl != null) ctrl.maxLength = $(this).attr('data-val-length-max');
        }
    });

    //For decimal values
    $('[data-val-range-max]').each(function (index) {
        var itmID = $(this).attr('id');
        if (itmID != null) {
            var ctrl = document.getElementById(itmID);
            if (ctrl != null) ctrl.maxLength = $(this).attr('data-val-range-max').toString().length + 3; //+3 is for decimal digits
        }
    });

    //parseFunction($("#workingArea"));
    //CenterChildWindow();
}

function failurePageLoad(cnt, cnt1) {
    if ((cnt != null) && (cnt.responseText == null))
        showErrorMessage(cnt);
    else if ((cnt == null) || (cnt.responseText == null) || (cnt.responseText == ""))
        showErrorMessage("Error while retriving data, Please try again later.");
    else
        showErrorMessage(cnt.responseText);
}

function pageLoadCompleted(ajaxContext) {
    //hideLoadingMask();
    //alert(ajaxContext);
    //alert(ajaxContext.get_request());
    //var url = ajaxContext.get_request().get_url();
    //alert(url);
}

/*
    GRID METHODS
*/

function restoreNoRecordsText() {
    if ($('#ExportType') && kendoHeaderDropDown != null) {
        $("#ExportType").kendoDropDownList({
            optionLabel: {
                Text: "Select Export....",
                Value: ""
            },
            dataTextField: "Text",
            dataValueField: "Value",
            dataSource: kendoHeaderDropDown
        });
    }
    $("tr.t-no-data td").html("No records to display");
}

function onGridError(e) {
    //`this` is the DOM element of the grid
    this.cancelChanges();
    var value = e.xhr.responseText;
    var grid = $(this).data('kendoGrid');

    //the current XMLHttpRequest object
    var xhr = e.XMLHttpRequest;
    //the text status of the error - 'timeout', 'error' etc.
    var status = e.status;

    if (e.status == 'error') {
        if (e.xhr.status == "404") {
            alert("requested url not found")
            return;
        }
        if (e.xhr.status == "500") {
            alert(e.xhr.responseText);
        }
    }

    if (e.status == "modelstateerror" && e.modelState) {
        var message = "Error: \n";
        $.each(e.modelState, function (key, value) {
            if ('errors' in value) {
                $.each(value.errors, function () {
                    message += this + "\n";
                });
            }
        });

        alert(message);
    }
    e.preventDefault();

    //e.preventDefault();
    //failurePageLoad();
}

var kendoHeaderDropDown;
function defaultGridReadMethod(e1) {
    var state = {
        page: e1.page,
        pageSize: e1.pageSize,
        sort: e1.sort,
        filter: e1.filter
    };

    return {
        gridState: JSON.stringify(state)
    };
}

/**
 * 
 * Export methods
 */

function exportToExcel(url) {

    var grid = $("#DetailsGrid").data("kendoGrid");
    grid.saveAsExcel();
}

function exportToPDF(url) {
    var grid = $("#DetailsGrid").data("kendoGrid");
    grid.saveAsPDF();

    //exportCurrentGridData(url + '\\ExportToPDF');
}

function exportToExcelCustom(url) {
    exportCurrentGridData(url + '\\ExportToExcel');
}

function exportToPDFCustom(url) {
    exportCurrentGridData(url + '\\ExportToPDF');
}

function exportCurrentGridData(url) {
    var data1 = null;
    if (typeof getFiltersForExport === "function")
        data1 = getFiltersForExport();

    var grid1 = $("#DetailsGrid").data("kendoGrid");
    var data = grid1.dataSource.filter;

    var qry = jQuery.param(data1);
    window.open('\\' + url + '?' + qry);
}

//Function for handling export excel column width (By default columns are coming with tiny width)
function gridExportToExcelHandler(e) {
    debugger;

    var sheet = e.workbook.sheets[0];
    sheet.frozenRows = 1;
    sheet.name = "Orders";

    var columns = sheet.columns;

    //var data = e.sender.dataSource.view();
    //for (var i = 0; i < data.length; i++) {
    //    for (var col = 0; col < columns.length; col++) {
    //        var template = kendo.template(e.sender.columns[col].template)
    //        sheet.rows[i + 1].cells[col].value = template(data[col]);
    //    }
    //}

    columns.forEach(function (column) {
        delete column.width;
        column.autoWidth = true;
    });
}

/*
    MESSAGE METHODS
*/

function showErrorMessage(msg) {
    window.alert(msg);
}

function showSuccessMessage(message) {
    alert(message);
    //    $.when(kendo.ui.ExtAlertDialog.show({
    //        message: message,
    //        icon: "k-ext-question"
    //    })
    //).done(function (e) {
    //    // alert("User clicked the OK button")
    //    //console.log("User clicked the OK button");
    //});
}

function openChildWindowItem(name, title, index, url) {
    // console.log("Index:" + index);
    openChildWindow(name, title, index, url, 900, 550);
}

//var AddItemwindow;
var currentChildWindow;
function openChildWindow(name, title, index, url, width, height) {
    var name = document.getElementById("CustomizeGridColumnWindow");
    //$(name).kendoWindow({
    //    title: title,
    //    visible: false,
    //    width: 700,
    //    height: 500,
    //    content: {
    //        url: url

    //    },

    //    draggable: false,
    //    modal: true,
    //    resizable: false
    //});
    //var window = $(name).data("kendoWindow");
    //sessionStorage.setItem("checkWindow", true);
    //AddItemwindow = window;
    //AddItemwindow.center();
    //AddItemwindow.open();

    //var container = $("#custom-menu");

    //$("#custom-menu").css({ display: "none" });
    $(name).kendoWindow({
        title: title,
        visible: false,
        width: width,
        height: height,
        content: {
            url: url,
            data: { indexName: index }
        },
        actions: [
            "Maximize",
            "Close"
        ],
        draggable: false,
        modal: true,
        resizable: true
    });

    var window = $(name).data("kendoWindow");
    currentChildWindow = window;
    currentChildWindow.center();
    currentChildWindow.open();
    currentChildWindow.refresh();
}

function CancelGridPopUp(url) {
    debugger;
    parent.parent.CloseGridFromPopUpWindow(url);
}

function CloseGridFromPopUpWindow(url) {
    debugger;
    // alert("" + window.parent);
    currentChildWindow.close();
    //alert(showAdvanceSearch);
    showAdvanceSearch = true;
    loadDefaultPage(url);
    //var container = parent.window.doc.getElementById("#custom-menu");
    //container.hide();

    //$('#DetailsGrid').data('kendoGrid').dataSource.read();
    //window.location = window.location;
}

function changeColumnGrid(e) {
    debugger;
    var controllerName = $("#" + e.id).attr("controllerName");
    var gridIndexName = $("#" + e.id).attr("valueID");
    var pageName = $("#" + e.id).attr("pageName");

    openChildWindowItem("#upload" + controllerName + "Window", "CustomizeGridColumn", gridIndexName, "/DynamicGrid/Index?controllerName=" + controllerName + "&pageName=" + pageName + "&Isdynamic=" + true);
}

//function Listbox_Move(ListID, direction) {
//    var listbox = document.getElementById(ListID);
//    var selIndex = listbox.selectedIndex;
//    if (-1 == selIndex) {
//        $.when(KendoErrorMsg("Please Select any options to move ")
//        ).done(function () {

//        });

//    }
//    var increment = -1;
//    if (direction == 'up') {
//        increment = -1;
//    }
//    else {
//        increment = 1;
//    }
//    if ((selIndex + increment) < 0 || (selIndex + increment) > (listbox.options.length - 1)) {
//        return;
//    }
//    var selValue = listbox.options[selIndex].value;
//    var selText = listbox.options[selIndex].text;
//    listbox.options[selIndex].value = listbox.options[selIndex + increment].value;
//    listbox.options[selIndex].text = listbox.options[selIndex + increment].text;

//    listbox.options[selIndex + increment].value = selValue;
//    listbox.options[selIndex + increment].text = selText;

//    listbox.selectedIndex = selIndex + increment;
//}

//var objarray = [];
//function spliceObjArray(value) {
//    for (var i in objarray) {
//        if (objarray[i].keyVal == value) {
//            objarray.splice(i, 1);
//            break; //Stop this loop, we found it!
//        }
//    }
//}

function showConfirmMessage(message) {
    return confirm(message);
}

function Sever_UpdateData(url, data, successCallBack, failureCallBack) {
    $.ajax({
        url: url,
        type: "GET",
        data: data,
        success: function (data) {
            if (successCallBack != null)
                successCallBack(data);
            else {
                if ((data != null) && (data != ''))
                    alert(data);
            }
        },
        failure: function (data) {
            if (failureCallBack != null)
                failureCallBack(data);
            else {
                if (data != null)
                    alert(data.responseText);
                else
                    alert("Unknown Error Occurred");
            }
        },
        error: function (data) {
            if (failureCallBack != null)
                failureCallBack(data);
            else {
                if (data != null)
                    alert(data.responseText);
                else
                    alert("Unknown Error Occurred");
            }
        }
    });
}

function Sever_PostData(url, data, successCallBack, failureCallBack) {
    $.ajax({
        type: "POST",
        url: url,
        data: data,

        success: function (responce) {
            //debugger
            //alert(response);
            if (successCallBack != null) successCallBack(responce);
        },
        failure: function (responce) {
            //debugger;
            //alert(response.responseText);
            if (failureCallBack != null)
                failureCallBack(responce);
            else
                alert(response.responseText);
        },
        error: function (responce) {
            //debugger;
            if (failureCallBack != null)
                failureCallBack(responce);
            else
                alert(response.responseText);
        }
    });
}


/************************** */

function printBarcode(url, data) {
    $.ajax({
        url: url,
        type: "POST",
        //dataType: "json",
        data: data,
        success: function (response) {
            CallPrint(response);
        },
        failure: function (response) {
            showErrorMessage(response.responseText);
        },
        error: function (response) {
            showErrorMessage(response.responseText);
        }
    });
}

function printRawBarcode(url, data) {
    $.ajax({
        url: url,
        type: "POST",
        //dataType: "json",
        data: data,
        success: function (response) {
            CallPrint(response);
        },
        failure: function (response) {
            showErrorMessage(response.responseText);
        },
        error: function (response) {
            showErrorMessage(response.responseText);
        }
    });
}

function viewBarcode(url, data) {
    $.ajax({
        url: url,
        type: "POST",
        //dataType: "json",
        data: data,
        success: function (response) {
            LoadBarcodeDataFromExternal(response);
        },
        failure: function (response) {
            showErrorMessage(response.responseText);
        },
        error: function (response) {
            showErrorMessage(response.responseText);
        }
    });
}

function CallPrint(data) {
    var strOldOne = window.location + "?" + Math.floor(Math.random());
    var WinPrint = window.open("", 'Print', 'left=0,top=0,width=500,height=500,toolbar=0,scrollbars=1,status=0');
    if (WinPrint == null) {
        alert("Unable to open print window");
    }

    WinPrint.document.write('<FONT>' + data + '</FONT>');
    WinPrint.document.close();
    WinPrint.focus();
    WinPrint.print();
    WinPrint.close();

    // WinPrint.opener.document.forms[0].reset();
    window.location = strOldOne;
}

function LoadBarcodeDataFromExternal(zpl) {
    debugger;
    zpl = zpl.replace("<BR>", "\n");

    var baseUrl = "https://api.labelary.com/v1/printers/8dpmm/labels/4x6/";

    var formData = new FormData();
    formData.append('file', zpl);

    var xhr = new XMLHttpRequest();
    xhr.onreadystatechange = function () { dataReadFromClient(this); };
    xhr.open('POST', baseUrl);
    xhr.setRequestHeader('Accept', 'application/pdf');
    xhr.responseType = 'blob';
    xhr.send(formData);
}

function dataReadFromClient(xhr) {
    debugger
    if (xhr.readyState == 4) {
        debugger;
        var totalCountHeader = xhr.getResponseHeader('X-Total-Count'); // received with all 200s and with some 404s
        if (xhr.status == 200) {
            var wurl = window.URL || window.webkitURL;
            var url = wurl.createObjectURL(xhr.response);
            var filename = 'labels.pdf';
            triggerDownload(url, filename);

            wurl.revokeObjectURL(url);
        } else if (xhr.status >= 400 && xhr.status <= 599) {
            var reader = new FileReader();
            reader.onload = function (e) {
                //labelDone(totalCountHeader, reader.result);
            };

            alert(xhr.statusText + "\r\nMaximum 50 labels only allowed");
        } else if (xhr.status == 0) {
        }
    }
}

function triggerDownload(url, filename) {
    var a = document.createElement('a');
    a.href = url;
    a.download = filename;
    a.style = 'display: none';
    document.body.appendChild(a);
    a.click();
    document.body.removeChild(a);
}

/**
* Master data Popup window
**/
function openItemPopupWindow(itemCode, itemID) {
    var params = {
        itemCode: itemCode,
        itemID: itemID
    };

    var url = '/Item/ItemDetails?' + jQuery.param(params);
    openChildWindow('#popupWindowControl', 'Item Details', -1, url, 1500, 750);
}

function onMenuSelected(e) {

}