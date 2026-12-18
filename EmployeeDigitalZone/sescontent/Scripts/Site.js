var idprefix = "ContentPlaceHolder1_";
var lstRH = []; var lstMainComponent = [];
var HostelRhCode; var ChildEduRhCode; var OwnCarFuelRhCode; var NPSEmployerRHCode; var NPSEmployeeRHCode; var CarleaseFuelRhCode; var GiftRhCode; var CarLeaseMainComp; var ConveyanceRhCode; var OwnCarDriverRhCode; var CarLeaseDriverRhCode;
var islocked = 0; var iscarownedlocked = 0;
var owncarfuelval = -1; var owncardriverval = -1; var carleasefuelval = -1; var carleasedriverval = ""; var conveyanceval = -1; var TMiscAmountorg = 0; var TRemMiscAmountorg = 0;
$(document).ready(function () {
    var EMPRHList = $("#" + idprefix + "hdnEMPRH").val();
    lstRH = JSON.parse(EMPRHList);
    var MainComponentList = $("#" + idprefix + "hdnMainComponent").val();
    lstMainComponent = JSON.parse(MainComponentList);
    // Modify by Manish Date 18-03-2019 
    //TMiscAmountorg = parseFloat($("#" + idprefix + "txtMiscAmount").text());
    //TRemMiscAmountorg = parseFloat($("#" + idprefix + "txtRemMiscAmount").text());
    if (lstRH.length > 0) {
        var filteredlstRH = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "Hostel Allowance";
        });
        if (filteredlstRH.length > 0) {
            HostelRhCode = filteredlstRH[0].RHCode;
        }
        else {
            HostelRhCode = 0;
        }
        var filteredChildEducation = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "Child Education Allowance";
        });
        if (filteredChildEducation.length > 0) {
            ChildEduRhCode = filteredChildEducation[0].RHCode;
        }
        else {
            ChildEduRhCode = 0;
        }
        var filteredOwnCarFuel = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "Own Car Fuel & Maintenance";
        });
        if (filteredOwnCarFuel.length > 0) {
            OwnCarFuelRhCode = filteredOwnCarFuel[0].RHCode;
        }
        else {
            OwnCarFuelRhCode = 0;
        }
        var filteredNPSEmployer = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "NPS Employer Contribution";
        });
        if (filteredNPSEmployer.length > 0) {
            NPSEmployerRHCode = filteredNPSEmployer[0].RHCode;
        }
        else {
            NPSEmployerRHCode = 0;
        }
        var filteredNPSEmployee = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "NPS Employee Contribution";
        });
        if (filteredNPSEmployee.length > 0) {
            NPSEmployeeRHCode = filteredNPSEmployee[0].RHCode;
        }
        else {
            NPSEmployeeRHCode = 0;
        }
        var filteredCarLeaseFuel = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "Car Lease Fuel & Maintenance";
        });
        if (filteredCarLeaseFuel.length > 0) {
            CarleaseFuelRhCode = filteredCarLeaseFuel[0].RHCode;
        }
        else {
            CarleaseFuelRhCode = 0;
        }
        var filteredCarLeaseDriver = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "Car Lease Driver";
        });
        if (filteredCarLeaseDriver.length > 0) {
            CarLeaseDriverRhCode = filteredCarLeaseDriver[0].RHCode;
        }
        else {
            CarLeaseDriverRhCode = 0;
        }
        var filteredGiftCoupon = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "Gift Coupon";
        });
        if (filteredGiftCoupon.length > 0) {
            GiftRhCode = filteredGiftCoupon[0].RHCode;
        }
        else {
            GiftRhCode = 0;
        }
        //var filteredConveyance = $(lstRH).filter(function (idx) {
        //    return lstRH[idx].RHDesc === "Conveyance Allowance";
        //});
        //if (filteredConveyance.length > 0) {
        //    ConveyanceRhCode = filteredConveyance[0].RHCode;
        //}
        //else {
        //    ConveyanceRhCode = 0;
        //}
        var Filteredownedcardriver = $(lstRH).filter(function (idx) {
            return lstRH[idx].RHDesc === "Own Car Driver";
        });
        if (Filteredownedcardriver.length > 0) {
            OwnCarDriverRhCode = Filteredownedcardriver[0].RHCode;
        }
        else {
            OwnCarDriverRhCode = 0;
        }
    }
    if (lstMainComponent.length > 0) {
        var filteredlstMainCarLease = $(lstMainComponent).filter(function (idx) {
            return lstMainComponent[idx].Description === "Car Lease";
        });
        if (filteredlstMainCarLease.length > 0) {
            CarLeaseMainComp = filteredlstMainCarLease[0].MainComponentId;
        }
        else {
            CarLeaseMainComp = 0;
        }
    }
    
    ShowControl();
})
$(".txtcls").on("keypress", function (e) {
    //alert(e.which);
    if (e.which != 8 && e.which != 0 && ((e.which < 48 || e.which > 57))) {
        e.preventDefault();
    }
});
function ShowControl() {
    ShowControlCarLease();
    ShowControlChildEducation();
    var Total = 0;
    
    for (i = 0; i < lstRH.length; i++) {
        if ($("#" + idprefix + "txt" + lstRH[i].RHCode).val() != "0" && lstRH[i].IsSubmit == true || (lstRH[i].IsITDPlanB == true)) {
            $("#" + idprefix + "txt" + lstRH[i].RHCode).prop("disabled", true);
            if (lstRH[i].RHDesc === "Child Education Allowance") {
                $("input:radio[name=rdc" + ChildEduRhCode + "]").prop("disabled", true);
                $("input:checkbox[name=chkc" + ChildEduRhCode + "]").prop("disabled", true);
                $("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", false);
            }
            if (lstRH[i].RHDesc === "Hostel Allowance") {
                $("input:radio[name=rd" + HostelRhCode + "]").prop("disabled", true);
                $("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", true);
            }
            if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != "0" && lstRH[i].RHDesc === "Own Car Fuel & Maintenance") {
                $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", true);
            }
            if ((lstRH[i].RHDesc === "Car Lease Fuel & Maintenance" && $("#" + idprefix + "txt" + CarleaseFuelRhCode).val() != 0) || (lstRH[i].RHDesc === "Car Lease Driver" && $("#" + idprefix + "txt" + CarLeaseDriverRhCode).val() != 0)) {
                $("input:radio[name=rd" + CarLeaseMainComp + "]").prop("disabled", true);
            }

            var currentmonth; var currentyear;
            var currentdate = new Date();
            currentmonth = currentdate.getMonth() + 1;
            currentyear = currentdate.getFullYear();

            if (lstRH[i].RHCode == OwnCarFuelRhCode) {
                var owncarfuelsubmitMonth = 0; var owncarfuelsubmityear = 0;
                var dateString = lstRH[i].SubmitDate.substr(6);
                var currentTime = new Date(parseInt(dateString));
                owncarfuelsubmitMonth = currentTime.getMonth() + 1;
                owncarfuelsubmityear = currentTime.getFullYear();
                if (currentyear > owncarfuelsubmityear && $("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1") {
                    $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
                    $("#rdcc3" + OwnCarFuelRhCode).prop("checked", true);
                }
                else if (currentyear = owncarfuelsubmityear && currentmonth > owncarfuelsubmitMonth && $("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1") {
                    $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
                    $("#rdcc3" + OwnCarFuelRhCode).prop("checked", true);
                }
            }
            else if (lstRH[i].RHCode == OwnCarDriverRhCode) {
                var owncarDriversubmitMonth = 0; var owncarDriversubmityear = 0;
                var dateString = lstRH[i].SubmitDate.substr(6);
                var currentTime = new Date(parseInt(dateString));
                owncarDriversubmitMonth = currentTime.getMonth() + 1;
                owncarDriversubmityear = currentTime.getFullYear();
                if (currentyear > owncarDriversubmityear && $("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1") {
                    $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(0);
                }
                else if (currentyear = owncarDriversubmityear && currentmonth > owncarDriversubmitMonth && $("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1") {
                    $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(0);
                }
            }
            //commented on 3rd April 2018
            //else if (lstRH[i].RHCode == ConveyanceRhCode) {
            //    var ConveyanceSubmitMonth = 0; var ConveyanceSubmitYear = 0;
            //    var dateString = lstRH[i].SubmitDate.substr(6);
            //    var currentTime = new Date(parseInt(dateString));
            //    ConveyanceSubmitMonth = currentTime.getMonth() + 1;
            //    ConveyanceSubmitYear = currentTime.getFullYear();
            //    if (currentyear > ConveyanceSubmitYear && (($("input:radio[name=rd" + CarLeaseMainComp + "]").is(":visible") && $("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1")) || (($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible") && $("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != "0") || ($("input:radio[name=rdcc" + OwnCarDriverRhCode + "]").is(":visible") && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != "0"))) {
            //        $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
            //    }
            //    else if (currentyear = ConveyanceSubmitYear && currentmonth > ConveyanceSubmitMonth && (($("input:radio[name=rd" + CarLeaseMainComp + "]").is(":visible") && $("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1")) || (($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible") && $("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != "0") || ($("input:radio[name=rdcc" + OwnCarDriverRhCode + "]").is(":visible") && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != "0"))) {
            //        $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
            //    }
            //}

        }
        $("#" + idprefix + "txt" + lstRH[i].RHCode).on("keypress", function (e) {
            if (e.which != 8 && e.which != 0 && ((e.which < 48 || e.which > 57) && e.which != 46)) {
                e.preventDefault();
            }
        });
        if (lstRH[i].RHCode != GiftRhCode) {
            if (!$("#" + idprefix + "txt" + lstRH[i].RHCode).is(':disabled')) {
                Total += parseFloat($("#" + idprefix + "txt" + lstRH[i].RHCode).val());

            }
        }

    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        if ($("#" + idprefix + "txt" + ChildEduRhCode).val() == 1 && $("#" + idprefix + "txtChild1Name").val() == "") {
            $("#" + idprefix + "divsave").show();
        }
        else if ($("#" + idprefix + "txt" + ChildEduRhCode).val() == 2 && ($("#" + idprefix + "txtChild1Name").val() == "" || $("#" + idprefix + "txtChild2Name").val() == "")) {
            $("#" + idprefix + "divsave").show();
        }
        else {
            $("#" + idprefix + "divsave").hide();
        }

    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        if ($("#" + idprefix + "txt" + ChildEduRhCode).val() == 1 && $("#" + idprefix + "txtChild1Name").val() == "") {
            $("#" + idprefix + "divsave").show();
        }
        else if ($("#" + idprefix + "txt" + ChildEduRhCode).val() == 2 && ($("#" + idprefix + "txtChild1Name").val() == "" || $("#" + idprefix + "txtChild2Name").val() == "")) {
            $("#" + idprefix + "divsave").show();
        }
        else {
            $("#" + idprefix + "divsave").hide();
        }

    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else {
        $("#" + idprefix + "divsave").show();
    }

}

function ShowControlChildEducation() {

    if ($("#" + idprefix + "txt" + ChildEduRhCode).val() == 100 || ($("#" + idprefix + "lblPrevOptedAmount" + ChildEduRhCode)[0].innerText == 100)) {
        $("#rdc1" + ChildEduRhCode).prop("checked", true);
        $("#chkc" + ChildEduRhCode).prop("checked", true);
        $("#spnrdc").show();
        $("#divChild2Row").hide();
        $("#rd2" + HostelRhCode).hide();
        $("#spn" + HostelRhCode).hide();

        $("#" + idprefix + "txt" + ChildEduRhCode).val(100);
        $("#" + idprefix + "lblTaxable" + ChildEduRhCode)[0].innerText = 100

    }
    else if ($("#" + idprefix + "txt" + ChildEduRhCode).val() == 200 || ($("#" + idprefix + "lblPrevOptedAmount" + ChildEduRhCode)[0].innerText == 200)) {
        $("#rdc2" + ChildEduRhCode).prop("checked", true);
        //$("input:radio[name=rdc" + ChildEduRhCode + "]").prop("disabled", true);
        $("#chkc" + ChildEduRhCode).prop("checked", true);
        //$("input:checkbox[name=chkc" + ChildEduRhCode + "]").prop("disabled", true);
        $("#spnrdc").show();
        $("#divChild2Row").show();
        $("#rd2" + HostelRhCode).show();
        $("#spn" + HostelRhCode).show();
        //$("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", false);

        $("#" + idprefix + "txt" + ChildEduRhCode).val(200);
        $("#" + idprefix + "lblTaxable" + ChildEduRhCode)[0].innerText = 0
    }
    else {
        $("#rdc1" + ChildEduRhCode).prop("checked", false);
        $("#rdc2" + ChildEduRhCode).prop("checked", false);
        $("#chkc" + ChildEduRhCode).prop("checked", false);
        // $("#rdcn" + ChildEduRhCode).prop("checked", false);
        $("#spnrdc").hide();
        $("input:checkbox[name=chkc" + ChildEduRhCode + "]").prop("disabled", false);
        $("#spnrdh").hide();
        $("#chkh" + HostelRhCode).prop("checked", false);
        $("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", true);
    }
    if ($("#rdc1" + ChildEduRhCode).is(':checked') || $("#rdc2" + ChildEduRhCode).is(':checked')) {
        $("#" + idprefix + "divChild").show();
    }
    else {
        $("#" + idprefix + "divChild").hide();
    }
    if ($("#" + idprefix + "txt" + HostelRhCode).val() == 300) {
        $("#rd1" + HostelRhCode).prop("checked", true);
        $("#chkh" + HostelRhCode).prop("checked", true);
        //$("#" + idprefix + "txt" + HostelRhCode).prop("readonly", true);
        //$("#" + idprefix + "txt" + HostelRhCode).addClass("readonly");
        //$("#" + idprefix + "txt" + HostelRhCode).attr('unselectable', 'on');

        $("#spnrdh").show();
    }
    else if ($("#" + idprefix + "txt" + HostelRhCode).val() == 600) {
        $("#rd2" + HostelRhCode).prop("checked", true);
        //$("input:radio[name=rd" + HostelRhCode + "]").prop("disabled", true);
        $("#chkh" + HostelRhCode).prop("checked", true);
        //$("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", true);
        $("#" + idprefix + "txt" + HostelRhCode).prop("readonly", true);
        $("#spnrdh").show();
    }
    else {
        $("#spnrdh").hide();
    }
    //if ($("#" + idprefix + "txtChild1Name").val() != "") {
    //    $("#" + idprefix + "txtChild1Name").prop("disabled", true);
    //    $("#" + idprefix + "cboChild1Gender").prop("disabled", true);
    //    $("#" + idprefix + "txtChild1DOB").prop("disabled", true);
    //}
    //if ($("#" + idprefix + "txtChild2Name").val() != "") {
    //    $("#" + idprefix + "txtChild2Name").prop("disabled", true);
    //    $("#" + idprefix + "cboChild2Gender").prop("disabled", true);
    //    $("#" + idprefix + "txtChild2DOB").prop("disabled", true);
    //}
}
function ShowControlCarLease() {
    if ($("#" + idprefix + "txt8").is(":visible")) {
        if ($("#" + idprefix + "txt8").val() != 0 || $("#" + idprefix + "txt9").val() != 0) {
            $("#rdn" + CarLeaseMainComp).prop("checked", true);
            //$("input:radio[name=rd9]").prop("disabled", true);
        }
    }
  //  debugger
    if (($("#" + idprefix + "txt" + CarleaseFuelRhCode).val() != 0 && $("#" + idprefix + "txt" + CarleaseFuelRhCode).val() != "") || ($("#" + idprefix + "txt" + CarLeaseDriverRhCode).val() != 0 && $("#" + idprefix + "txt" + CarLeaseDriverRhCode).val() != "") && $("#" + idprefix + "txt" + CarLeaseDriverRhCode).is(':visible') || ($("#" + idprefix + "lblPrevOptedAmount" + CarleaseFuelRhCode)[0].innerText != 0 && $("#" + idprefix + "lblPrevOptedAmount" + CarleaseFuelRhCode)[0].innerText != "")) {
        $("#rdy" + CarLeaseMainComp).prop("checked", true);

        //if ($("#" + idprefix + "txt" + CarleaseFuelRhCode).val() == 0) {
        //    $("#" + idprefix + "txt" + CarleaseFuelRhCode).val(1000);
        //}
        //if (!$("#" + idprefix + "txt" + CarleaseFuelRhCode).is(':disabled'))
        //{
        //    $("#" + idprefix + "txt" + CarleaseFuelRhCode).focus();
        //}
        //else if (!$("#" + idprefix + "txt" + CarLeaseDriverRhCode).is(':disabled')) {
        //    $("#" + idprefix + "txt" + CarLeaseDriverRhCode).focus();
        //}
    }
    else {
        $("#rdn9").prop("checked", true);
    }
    if ($("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1") {

        // updated by Manish Date 26-03-2019 

        //$("#" + idprefix + "txt8").prop("disabled", true);
        //$("#" + idprefix + "txt9").prop("disabled", true);
        //$("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", true);
        //$("#" + idprefix + "txt10").prop("disabled", false);
        //$("#" + idprefix + "txt11").prop("disabled", false);
        //$("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
        //$("#" + idprefix + "lblTaxable" + OwnCarDriverRhCode).text(0);
        //// $("#" + idprefix + "lblTaxable" + ConveyanceRhCode).text(0);

       
        if ($("#" + idprefix + "txt" + CarleaseFuelRhCode).val() == 0 || $("#" + idprefix + "txt" + CarleaseFuelRhCode).val() == "") {
            //$("#" + idprefix + "txt10").prop("disabled", true);
            //$("#" + idprefix + "txt11").prop("disabled", true);
            $("input:radio[name=rd" + CarLeaseMainComp + "]").prop("disabled", true);
            //  $("#" + idprefix + "txt10").val($("#" + idprefix + "lblPrevOptedAmount" + CarleaseFuelRhCode)[0].innerText);
            // $("#" + idprefix + "lblTaxable10")[0].innerText = parseFloat($("#" + idprefix + "lblElg10")[0].innerText) - parseFloat($("#" + idprefix + "lblPrevOptedAmount" + CarleaseFuelRhCode)[0].innerText)
            $("#" + idprefix + "txt10").val(1000);
            $("#" + idprefix + "lblTaxable10")[0].innerText = parseFloat($("#" + idprefix + "lblElg10")[0].innerText) - 1000
        }
       
       
    }
    else {
        $("#" + idprefix + "txt8").prop("disabled", false);
        $("#" + idprefix + "txt9").prop("disabled", false);
        $("#" + idprefix + "txt10").prop("disabled", true);
        $("#" + idprefix + "txt11").prop("disabled", true);
        if (($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != "0" || $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != "0") && $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible")) {
            $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(0);
            //$("#" + idprefix + "lblTaxable" + ConveyanceRhCode).text(0);
        }
        //if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible") && ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == "0" && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() == "0") && $("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0) {
        if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible") && ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == "0" && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() == "0")) {
            $("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + OwnCarDriverRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(0);
        }
    }
    if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible") && $("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == 1800) {
        $("#rdcc1" + OwnCarFuelRhCode).prop("checked", true);
        $("#" + idprefix + "lblElg" + OwnCarFuelRhCode).text(1800);
    }
    else if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible") && $("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == 2400) {
        $("#rdcc2" + OwnCarFuelRhCode).prop("checked", true);
        $("#" + idprefix + "lblElg" + OwnCarFuelRhCode).text(2400);
        // $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", true);
    }
    else {
        //$("#rdcc1" + OwnCarFuelRhCode).prop("checked", false);
        //$("#rdcc2" + OwnCarFuelRhCode).prop("checked", false);
        $("#rdcc3" + OwnCarFuelRhCode).prop("checked", true);
        $("#" + idprefix + "lblElg" + OwnCarFuelRhCode).text(0);
        $("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
        $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
        $("#" + idprefix + "txt" + OwnCarFuelRhCode).prop("disabled", true);
    }
    //if (($("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1") || ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]:checked").val() != 0) && $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").is(":visible")) {
    //    $("#" + idprefix + "txt" + ConveyanceRhCode).prop("disabled", true);
    //}
    //else {
    //    $("#" + idprefix + "txt" + ConveyanceRhCode).prop("disabled", false);
    //}

}

function ValidOnChange(txt, e, hdn) {
    console.log("ValidOnChange");
    var txtid = txt.id;
    var rhcode = txtid.substring(idprefix.length + 3);
    if (rhcode == NPSEmployeeRHCode) {
        if (((txt.value != "0") && txt.value < 500)) {
            e.preventDefault();
            $("#" + txtid).val(500);
        }
    }
}
function ValidMax(txt, e, hdn) {
    console.log("ValidMax");
    //e.preventDefault();
    var txtid = txt.id;
    var rhcode = txtid.substring(idprefix.length + 3);
    var isFixed = $("#" + hdn + rhcode).val();
    //var filteredlstRH = $(lstRH).filter(function (idx) {
    //    return lstRH[idx].RHDesc === "Hostel Allowance";
    //});
    //var filteredChildEducation = $(lstRH).filter(function (idx) {
    //    return lstRH[idx].RHDesc === "Child Education Allowance";
    //});

    // alert($("#" + hdn + rhcode).val());
    //$("#" + idprefix + "txt" + lstRH[i].RHCode).on("keydown keyup", function (e) {

    if (e.keyCode != 46 && e.keyCode != 8) {
        if (parseFloat(txt.value) > parseFloat($("#" + idprefix + "lblElg" + rhcode).text())) {
            // if (txt.value > $("#lblElg" + rhcode).text()) {
            e.preventDefault();
            $("#" + txtid).val($("#" + idprefix + "lblElg" + rhcode).text());
        }
        if (rhcode == NPSEmployerRHCode) {
            if (((txt.value != "0") && txt.value.length > 3 && (parseFloat(txt.value) < 500))) {
                e.preventDefault();
                $("#" + txtid).val(500);
            }
        }
        if (rhcode == NPSEmployeeRHCode) {
            if (((txt.value != "0") && txt.value.length > 3 && (parseFloat(txt.value) < 500))) {
                e.preventDefault();
                $("#" + txtid).val(500);
            }
        }
        if (rhcode == CarleaseFuelRhCode) {
            if ((txt.length >= 4 && (parseFloat(txt.value) < 1000))) {
                e.preventDefault();
                $("#" + txtid).val(1000);
            }
        }
        if ((isFixed == "True") && rhcode != HostelRhCode && rhcode != ChildEduRhCode && rhcode != OwnCarFuelRhCode) {
            if (((txt.value != "0") && (parseFloat(txt.value) != parseFloat($("#" + idprefix + "lblElg" + rhcode).text())))) {
                e.preventDefault();
                $("#" + txtid).val($("#" + idprefix + "lblElg" + rhcode).text());
            }

        }
        else if ((isFixed == "True") && rhcode == OwnCarFuelRhCode) {
            if (parseFloat(txt.value) != $("#" + idprefix + "lblElg" + rhcode).text()) {
                e.preventDefault();
                $("#" + txtid).val($("#" + idprefix + "lblElg" + rhcode).text());
            }
        }
        else if ((isFixed == "True") && rhcode == HostelRhCode) {
            var HostelSelChild = $("input:radio[name=rd" + rhcode + "]:checked").val();
            if (HostelSelChild == 1) {
                if (parseFloat(txt.value) != 300) {
                    e.preventDefault();
                    $("#" + txtid).val(300);
                }
            }
            else if (HostelSelChild == 2) {
                if (parseFloat(txt.value) != parseFloat($("#" + idprefix + "lblElg" + rhcode).text())) {
                    e.preventDefault();
                    $("#" + txtid).val($("#" + idprefix + "lblElg" + rhcode).text());
                }
            }
            else {
                $("#" + txtid).val(0);
            }
        }
        if ((isFixed == "True") && rhcode == ChildEduRhCode) {
            var ChildEduSelChild = $("input:radio[name=rdc" + rhcode + "]:checked").val();
            if (ChildEduSelChild == 1) {
                if (parseFloat(txt.value) != 100) {
                    e.preventDefault();
                    $("#" + txtid).val(100);
                }
            }
            else if (ChildEduSelChild == 2) {
                if (parseFloat(txt.value) != parseFloat($("#" + idprefix + "lblElg" + rhcode).text())) {
                    e.preventDefault();
                    $("#" + txtid).val($("#" + idprefix + "lblElg" + rhcode).text());
                }
            }
            else {
                $("#" + txtid).val(0);
            }
        }
    }



}
function setDefaultVal(txt) {
    console.log("setDefaultVal");
    var txtid = txt.id;
    var rhcode = txtid.substring(idprefix.length + 3);
    var isDisabled = $('#' + txtid).prop('disabled');
    if (txt.value == "") {
        $("#" + txtid).val(0);
    }
    if ((rhcode == CarleaseFuelRhCode) && (isDisabled == false) && (parseFloat(txt.value) < 1000)) {
        $("#" + txtid).val(1000);
    }
    else if ((rhcode == NPSEmployerRHCode) && (isDisabled == false) && (txt.value != "0") && (parseFloat(txt.value) < 500)) {
        $("#" + txtid).val(500);
    }
    else if ((rhcode == NPSEmployeeRHCode) && (isDisabled == false) && (txt.value != "0") && (parseFloat(txt.value) < 500)) {
        $("#" + txtid).val(500);
    }
    //else if ((rhcode == OwnCarFuelRhCode) && (parseFloat(txt.value) !=0)) {
    //    $("#" + idprefix + "txt" + ConveyanceRhCode).prop("disabled", true);
    //}

}
function funcarlease(rdheader) {
    var rdid = rdheader.id;
    var i = rdid.substring(3);

    console.log("Test1:", rdid);
    console.log("i:", i);

    // Modify by Manish Date 18-03-2019 
    //var TmiscAmt = parseFloat($("#" + idprefix + "txtMiscAmount").text());
    //alert(rdheader.value);
    if (rdheader.value == 0) {
        if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == "0") {
            $("#" + idprefix + "txt8").prop("disabled", false);
        }
        if ($("#" + idprefix + "txt" + OwnCarDriverRhCode).val() == "0") {
            $("#" + idprefix + "txt9").prop("disabled", false);
        }

        $("#" + idprefix + "txt10").prop("disabled", true);
        $("#" + idprefix + "txt11").prop("disabled", true);
        $("#" + idprefix + "txt10").val(0);
        //if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == "0" && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() == "0" && $("#" + idprefix + "txt" + ConveyanceRhCode).val() == "0") {
        //    $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(parseFloat($("#" + idprefix + "lblElg" + CarleaseFuelRhCode).text()));
        //    $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(parseFloat($("#" + idprefix + "lblElg" + CarLeaseDriverRhCode).text()));
        //}
        //if ($("#" + idprefix + "txt" + ConveyanceRhCode).val() == "0") {
        $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(parseFloat($("#" + idprefix + "lblElg" + CarleaseFuelRhCode).text()));
        $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(parseFloat($("#" + idprefix + "lblElg" + CarLeaseDriverRhCode).text()));
        //}
        $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", false);
    }
    else {
        // $("#div" + i).show(1000);
        $("#" + idprefix + "txt8").prop("disabled", true);
        $("#" + idprefix + "txt9").prop("disabled", true);
        $("#" + idprefix + "txt10").val(1000);
        $("#" + idprefix + "txt10").prop("disabled", false);
        $("#" + idprefix + "txt11").prop("disabled", false);
        //$("#" + idprefix + "txt" + ConveyanceRhCode).prop("disabled", true);
        $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(parseFloat($("#" + idprefix + "lblElg" + CarleaseFuelRhCode).text()) - 1000);
        $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", true);
    }
    managecarleasedata();
}
function HostelAllowanceChild(rd) {
    var rdid = rd.id;
    var rhcode = rdid.substring(3);
    if (rd.value == 1) {
        $("#" + idprefix + "txt" + rhcode).val(300);
        var taxableamt = parseFloat($("#" + idprefix + "lblElg" + rhcode).text()) - 300;
        $("#" + idprefix + "lblTaxable" + rhcode).text(taxableamt);
    }
    else if (rd.value == 2) {
        $("#" + idprefix + "txt" + rhcode).val(600);
        var taxableamt = parseFloat($("#" + idprefix + "lblElg" + rhcode).text()) - 600;
        $("#" + idprefix + "lblTaxable" + rhcode).text(taxableamt);
    }
    //$("#" + idprefix + "txt" + rhcode).focus();
    calculateTotal();
}
function HostelAllowOpted(rd) {
    var rdid = rd.id;
    var rhcode = rdid.substring(4);
    $("#rd1" + rhcode).prop("checked", false);
    $("#rd2" + rhcode).prop("checked", false);
    if ($("#" + rdid).is(':checked')) {
        $("#spnrdh").show();
    }
    else {
        $("#" + idprefix + "txt" + rhcode).val(0);
        var taxableamt = parseFloat($("#" + idprefix + "lblElg" + rhcode).text());
        $("#" + idprefix + "lblTaxable" + rhcode).text(taxableamt);
        $("#spnrdh").hide();
    }
    calculateTotal();
}
function ChildEduAllowOpted(rd) {
    var rdid = rd.id;
    var rhcode = rdid.substring(4);
    if ($("#" + rdid).is(':checked')) {
        $("#spnrdc").show();

    }
        //else if (rd.value == "N") {
        //    $("#spnrdc").hide();
        //    $("#rdc1" + ChildEduRhCode).prop("checked", false);
        //    $("#rdc2" + ChildEduRhCode).prop("checked", false);
        //    $("#divChild").hide();
        //    $("#" + idprefix + "txt" + rhcode).val(0);
        //    $("#rd1" + HostelRhCode).prop("checked", false);
        //    $("#rd2" + HostelRhCode).prop("checked", false);
        //    $("#" + idprefix + "txt" + HostelRhCode).val(0);
        //    $("input:radio[name=rd" + HostelRhCode + "]").prop("disabled", false);
        //}
    else {
        var taxableamt = parseFloat($("#" + idprefix + "lblElg" + rhcode).text());
        $("#" + idprefix + "lblTaxable" + rhcode).text(taxableamt);
        $("#spnrdc").hide();
        $("#rdc1" + ChildEduRhCode).prop("checked", false);
        $("#rdc2" + ChildEduRhCode).prop("checked", false);
        $("#" + idprefix + "divChild").hide();
        $("#" + idprefix + "txt" + rhcode).val(0);
        
        $("#rd1" + HostelRhCode).prop("checked", false);
        $("#rd2" + HostelRhCode).prop("checked", false);
        $("#" + idprefix + "txt" + HostelRhCode).val(0);
        $("#" + idprefix + "lblTaxable" + HostelRhCode).text(600);


        $("input:radio[name=rd" + HostelRhCode + "]").prop("disabled", false);
        $("#spnrdh").hide();
        $("#chkh" + HostelRhCode).prop("checked", false);
        $("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", true);
    }
    calculateTotal();
}
function ChildEduAllowanceChild(rd) {
    var rdid = rd.id;
    var rhcode = rdid.substring(4);

    if (rd.value == 1) {
        $("#" + idprefix + "txt" + rhcode).val(100);
        var taxableamt = parseFloat($("#" + idprefix + "lblElg" + rhcode).text()) - $("#" + idprefix + "txt" + rhcode).val();
        $("#" + idprefix + "lblTaxable" + rhcode).text(taxableamt);
        $("#" + idprefix + "divChild").show();
        $("#divChild2Row").hide();
        //$("#rd1" + HostelRhCode).prop("checked", true);
        //$("#" + idprefix + "txt" + HostelRhCode).val(300);
        //$("input:radio[name=rd" + HostelRhCode + "]").prop("disabled", true);
        $("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", false);
        $("#rd2" + HostelRhCode).hide();
        $("#spn" + HostelRhCode).hide();
    }
    else if (rd.value == 2) {
        $("#" + idprefix + "txt" + rhcode).val(200);
        var taxableamt = parseFloat($("#" + idprefix + "lblElg" + rhcode).text()) - $("#" + idprefix + "txt" + rhcode).val();
        $("#" + idprefix + "lblTaxable" + rhcode).text(taxableamt);
        $("#" + idprefix + "divChild").show();
        $("#divChild2Row").show();
        //$("#rd2" + HostelRhCode).prop("checked", true);
        //$("#" + idprefix + "txt" + HostelRhCode).val(600);
        //$("input:radio[name=rd" + HostelRhCode + "]").prop("disabled", true);
        $("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", false);
        $("#rd2" + HostelRhCode).show();
        $("#spn" + HostelRhCode).show();
    }
    else {
        $("#" + idprefix + "divChild").hide();
        //$("#rd1" + HostelRhCode).prop("checked", false);
        //$("#" + idprefix + "txt" + HostelRhCode).val(0);
        //$("input:radio[name=rd" + HostelRhCode + "]").prop("disabled", false);
        $("#chkh" + HostelRhCode).prop("checked", false);
        $("input:checkbox[name=chkh" + HostelRhCode + "]").prop("disabled", true);
        $("#spnrdh").hide();

    }
    $("#rd1" + HostelRhCode).prop("checked", false);
    $("#rd2" + HostelRhCode).prop("checked", false);
    $("#" + idprefix + "txt" + HostelRhCode).val(0);
    $("#" + idprefix + "lblTaxable" + HostelRhCode).text(600);

    calculateTotal();
}
function calculateTotal() {
    var Total = 0;
    for (i = 0; i < lstRH.length; i++) {
        if (lstRH[i].RHCode != GiftRhCode && lstRH[i].RHCode != NPSEmployeeRHCode) {
            if (!$("#" + idprefix + "txt" + lstRH[i].RHCode).is(':disabled')) {
                {
                    Total += parseFloat($("#" + idprefix + "txt" + lstRH[i].RHCode).val());
                }
            }
        }
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else {
        $("#" + idprefix + "divsave").show();
    }
    // Modify by Manish Date 18-03-2019 
    //var TMiscAmount = parseFloat($("#" + idprefix + "txtMiscAmount").text());
    //var TRemMiscAmount = parseFloat($("#" + idprefix + "txtRemMiscAmount").text());

    //if (Total != 0) {
    //    TRemMiscAmount = TMiscAmount - Total;
    //    $("#" + idprefix + "txtRemMiscAmount").text(TRemMiscAmount);
    //}
    //else {
    //    $("#" + idprefix + "txtRemMiscAmount").text(0);
    //}

}
function CCCapacity(rd) {
    var rdid = rd.id;
    var rhcode = rdid.substring(5);
    if (rd.value == 1800) {
        $("#" + idprefix + "lblElg" + rhcode).text(1800);
        $("#" + idprefix + "lblTaxable" + rhcode).text(0);
        $("#" + idprefix + "txt" + rhcode).val(1800);
        $("#" + idprefix + "txt" + rhcode).prop("disabled", false);

    }
    else if (rd.value == 2400) {
        $("#" + idprefix + "lblElg" + rhcode).text(2400);
        $("#" + idprefix + "lblTaxable" + rhcode).text(0);
        $("#" + idprefix + "txt" + rhcode).val(2400);
        $("#" + idprefix + "txt" + rhcode).prop("disabled", false);
    }
    else if (rd.value == 0) {
        $("#" + idprefix + "lblElg" + rhcode).text(0);
        $("#" + idprefix + "lblTaxable" + rhcode).text(0);
        $("#" + idprefix + "txt" + rhcode).val(0);
        $("#" + idprefix + "txt" + rhcode).prop("disabled", true);
    }
    managecarowndata();
}
function isNumberKey(evt) {
    var charCode = (evt.which) ? evt.which : event.keyCode;
    if (charCode != 46 && charCode > 31
        && (charCode < 48 || charCode > 57))
        return false;
    return true;
}
$("#" + idprefix + "txtChild1DOB").datepicker({
    "showAnim": "fade",
    dateFormat: "dd-M-yy",
    minDate: -9125,
    maxDate: new Date(),
    changeMonth: true,
    changeYear: true,
    
});
$("#" + idprefix + "txtChild2DOB").datepicker({
    "showAnim": "fade",
    dateFormat: "dd-M-yy",
    minDate: -9125,
    maxDate: new Date(),
    changeMonth: true,
    changeYear: true
});
function ValidateData() {
    if ($("#" + idprefix + "divChild").is(":visible")) {
        if ($("#" + idprefix + "txtChild1Name").val() == "") {
            $("#" + idprefix + "txtChild1Name").prop('required', true);
            //return false;
        }
        else if ($('#' + idprefix + 'cboChild1Gender').val() == "") {
            $("#" + idprefix + "cboChild1Gender").prop('required', true);
            //return false;
        }
        else if ($('#' + idprefix + 'txtChild1DOB').val() == "") {
            $("#" + idprefix + "txtChild1DOB").prop('required', true);
            //return false;
        }
        if ($("#divChild2Row").is(":visible")) {
            if ($("#" + idprefix + "txtChild2Name").val() == "") {
                $("#" + idprefix + "txtChild2Name").prop('required', true);
                //return false;
            }
            else if ($('#' + idprefix + 'cboChild2Gender').val() == "") {
                $("#" + idprefix + "cboChild2Gender").prop('required', true);
                //return false;
            }
            else if ($('#' + idprefix + 'txtChild2DOB').val() == "") {
                $("#" + idprefix + "txtChild2DOB").prop('required', true);
                //return false;
            }
        }
    }



    return true;
}
function validateRHData() {
   
    if ((($('#' + idprefix + 'txt' + NPSEmployerRHCode).val() != "0") && (parseFloat($('#' + idprefix + 'txt' + NPSEmployerRHCode).val()) < 500))) {
        $('#' + idprefix + 'txt' + NPSEmployerRHCode).val(500);
        return false;
    }


    if ((($('#' + idprefix + 'txt' + NPSEmployeeRHCode).val() != "0") && (parseFloat($('#' + idprefix + 'txt' + NPSEmployeeRHCode).val()) < 500))) {
        $('#' + idprefix + 'txt' + NPSEmployeeRHCode).val(500)
        return false;
    }
    if ($("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1") {
        if (((parseFloat($('#' + idprefix + 'txt' + CarleaseFuelRhCode).val()) < 1000))) {
            $('#' + idprefix + 'txt' + CarleaseFuelRhCode).val(1000)
            return false;
        }
    }
    
    for (var i = 0; i < lstRH.length; i++) {
        var textBoxId = "ContentPlaceHolder1_txt" + lstRH[i]["RHCode"];
        if (($('#' + textBoxId).val() == "")){
            alert("Please enter declaration amount in " + ' "Tax Exempt Amount". ' + " If do not wish to opt then enter value 0 !!");
            return false;
        }
        if (($("#chkc5").is(':checked') && $("#rdc25").is(':checked')) && ($('#' + idprefix + 'txtChild1Name').val() == "" || $('#' + idprefix + 'cboChild1Gender').val() == "" || $('#' + idprefix + 'txtChild1DOB').val() == "" || $('#' + idprefix + 'txtChild2Name').val() == "" || $('#' + idprefix + 'cboChild2Gender').val() == "" || $('#' + idprefix + 'txtChild2DOB').val() == "")) {
            alert("Please enter child details ");
            return false;
        }
        if (($("#chkc5").is(':checked') && $("#rdc15").is(':checked')) && ($('#' + idprefix + 'txtChild1Name').val() == "" || $('#' + idprefix + 'cboChild1Gender').val() == "" || $('#' + idprefix + 'txtChild1DOB').val() == "")) {
            alert("Please enter child details ");
            return false;
        }
        
       
    }
    return true;
}
$(".readonly").keydown(function (e) {
    e.preventDefault();
});
function setTotalRemAmount(txt) {
    console.log("setTotalRemAmount");
    var txtid = txt.id;
    var rhcode = txtid.substring(idprefix.length + 3);
   // Modify by Manish Date 18--03-2019
    //var OriginialTMiscAmount = parseFloat($("#" + idprefix + "txtMiscAmount").text());
    //var TMiscAmount = parseFloat($("#" + idprefix + "txtMiscAmount").text());
    //var TRemMiscAmount = parseFloat($("#" + idprefix + "txtRemMiscAmount").text());
    //var TOptedMiscAmount = parseFloat($("#" + idprefix + "hdnOptedMiscAmount").val());

    var Total = 0;
    var owncarsubmit = false; var owncardriversubmit = false; var owncarfuelsubmitMonth = 0; var currentmonth; var owncarfuelsubmityear = 0; var currentyear; var owncarDriversubmitMonth = 0; var owncarDriversubmityear = 0;
    var ConveyanceSubmitMonth = 0; var ConveyanceSubmitYear = 0;
    for (i = 0; i < lstRH.length; i++) {
        if (lstRH[i].RHCode != GiftRhCode && lstRH[i].RHCode != NPSEmployeeRHCode) {
            if (!$("#" + idprefix + "txt" + lstRH[i].RHCode).is(':disabled')) {
                Total += parseFloat($("#" + idprefix + "txt" + lstRH[i].RHCode).val());
            }
            if (lstRH[i].RHCode == OwnCarFuelRhCode) {
                owncarsubmit = lstRH[i].IsSubmit;
                if (lstRH[i].IsSubmit == true) {
                    var dateString = lstRH[i].SubmitDate.substr(6);
                    var currentTime = new Date(parseInt(dateString));
                    owncarfuelsubmitMonth = currentTime.getMonth() + 1;
                    owncarfuelsubmityear = currentTime.getFullYear();
                }
            }
            if (lstRH[i].RHCode == OwnCarDriverRhCode) {
                owncardriversubmit = lstRH[i].IsSubmit;
                if (lstRH[i].IsSubmit == true) {
                    var dateString = lstRH[i].SubmitDate.substr(6);
                    var currentTime = new Date(parseInt(dateString));
                    owncarDriversubmitMonth = currentTime.getMonth() + 1;
                    owncarDriversubmityear = currentTime.getFullYear();
                }
            }
            //if (lstRH[i].RHCode == ConveyanceRhCode) {
            //    if (lstRH[i].IsSubmit == true) {
            //        var dateString = lstRH[i].SubmitDate.substr(6);
            //        var currentTime = new Date(parseInt(dateString));
            //        ConveyanceSubmitMonth = currentTime.getMonth() + 1;
            //        ConveyanceSubmitYear = currentTime.getFullYear();
            //    }
            //}
        }

    }
    console.log(txt.value);
    var taxableamt = parseFloat($("#" + idprefix + "lblElg" + rhcode).text()) - parseFloat(txt.value);
    $("#" + idprefix + "lblTaxable" + rhcode).text(taxableamt);
    

    // Modify by Manish Date 18-03-2019 
    // $("#" + idprefix + "hdnOptedMiscAmount").val(Total);

    //if ($("#hdnprevValue" + rhcode).val() != "") {
    //    TOptedMiscAmount = TOptedMiscAmount - parseFloat($("#hdnprevValue" + rhcode).val());
    //    TRemMiscAmount = TMiscAmount - TOptedMiscAmount;
    //}
    //if (rhcode != GiftRhCode)
    //{
    //    TOptedMiscAmount += parseFloat(txt.value);
    //    TRemMiscAmount = TMiscAmount - TOptedMiscAmount;
    //    $("#" + idprefix + "txtRemMiscAmount").text(TRemMiscAmount);
    //    $("#" + idprefix + "hdnOptedMiscAmount").val(TOptedMiscAmount);
    //    $("#hdnprevValue" + rhcode).val(txt.value);
    //}
    if (islocked == 0) {
        var currentdate = new Date();
        currentmonth = currentdate.getMonth() + 1;
        currentyear = currentdate.getFullYear();
        //if ($("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1" && $("input:radio[name=rd" + CarLeaseMainComp + "]").is(':visible')) {
        //    $("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
        //    $("#" + idprefix + "lblTaxable" + OwnCarDriverRhCode).text(0);
        //    $("#" + idprefix + "lblTaxable" + ConveyanceRhCode).text(0);
        //    if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != 0) {
        //        TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + OwnCarFuelRhCode).val());                   
        //    }
        //    if ($("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != 0) {
        //        TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + OwnCarDriverRhCode).val());                   
        //    }
        //    if ($("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0)
        //    {
        //        TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //    }
        //    if (currentyear >= owncarfuelsubmityear && currentmonth > owncarfuelsubmitMonth) {
        //        $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
        //    }
        //    if (currentyear >= owncarDriversubmityear && currentmonth > owncarDriversubmitMonth) {
        //        $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(0);
        //    }
        //    if (currentyear >= ConveyanceSubmitYear && currentmonth > ConveyanceSubmitMonth) {
        //        $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //    }
        //}

        //if(rhcode==OwnCarFuelRhCode) {
        //    if (($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != 0 || $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != 0) && $("#" + idprefix + "txt" + OwnCarFuelRhCode).is(':visible')) {
        //        TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + OwnCarFuelRhCode).val());
        //        TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + OwnCarDriverRhCode).val());
        //        TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //        $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(0);
        //        $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(0);
        //        $("#" + idprefix + "lblTaxable" + ConveyanceRhCode).text(0);
        //        if (currentyear >= ConveyanceSubmitYear && currentmonth > ConveyanceSubmitMonth) {
        //            $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //        }
        //    }               
        //    else if ($("#" + idprefix + "txt" + ConveyanceRhCode).is(':visible') && ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == 0 && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() == 0) && $("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0)
        //    {                  
        //        TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //        $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(0);
        //        $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(0);
        //        $("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
        //        $("#" + idprefix + "lblTaxable" + OwnCarDriverRhCode).text(0);
        //    }
        //}

        // Modify by Manish Date 18-03-2018
       // $("#" + idprefix + "txtMiscAmount").text(TMiscAmount);



        //islocked = 1;
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else {
        $("#" + idprefix + "divsave").show();
    }
    //if (Total != 0) {
    //    TRemMiscAmount = TMiscAmount - Total;
    //    $("#" + idprefix + "txtRemMiscAmount").text(TRemMiscAmount);
    //}
    //else {
    //    $("#" + idprefix + "txtRemMiscAmount").text(0);
    //}


    //}


}
function managecarleasedata() {
        // modify  by Manish Date 18-03-2019
   // var TMiscAmount = parseFloat($("#" + idprefix + "txtMiscAmount").text());
   // var TRemMiscAmount = parseFloat($("#" + idprefix + "txtRemMiscAmount").text());
   // var TOptedMiscAmount = parseFloat($("#" + idprefix + "hdnOptedMiscAmount").val());
    var Total = 0;
    var owncarsubmit = false; var owncardriversubmit = false; var owncarfuelsubmitMonth = 0; var currentmonth; var owncarfuelsubmityear = 0; var currentyear; var owncarDriversubmitMonth = 0; var owncarDriversubmityear = 0;
    var ConveyanceSubmitMonth = 0; var ConveyanceSubmitYear = 0; var ConveyanceSubmit = false; var isowncarfuelexist = 0; var isowncardriverexist = 0; var isconveyanceexist = 0; owncarfuelval = -1; owncardriverval = -1; conveyanceval = -1;
    for (i = 0; i < lstRH.length; i++) {
        if (lstRH[i].RHCode == OwnCarFuelRhCode) {

            owncarfuelval = lstRH[i].OptedAmount;
            owncarsubmit = lstRH[i].IsSubmit;
            if (lstRH[i].IsSubmit == true) {
                var dateString = lstRH[i].SubmitDate.substr(6);
                var currentTime = new Date(parseInt(dateString));
                owncarfuelsubmitMonth = currentTime.getMonth() + 1;
                owncarfuelsubmityear = currentTime.getFullYear();
            }
        }
        else if (lstRH[i].RHCode == OwnCarDriverRhCode) {
            owncardriverval = lstRH[i].OptedAmount;
            owncardriversubmit = lstRH[i].IsSubmit;
            if (lstRH[i].IsSubmit == true) {
                var dateString = lstRH[i].SubmitDate.substr(6);
                var currentTime = new Date(parseInt(dateString));
                owncarDriversubmitMonth = currentTime.getMonth() + 1;
                owncarDriversubmityear = currentTime.getFullYear();
            }
        }
        //else if (lstRH[i].RHCode == ConveyanceRhCode) {            
        //    conveyanceval = lstRH[i].OptedAmount;
        //    ConveyanceSubmit = lstRH[i].IsSubmit;
        //    if (lstRH[i].IsSubmit == true) {
        //        var dateString = lstRH[i].SubmitDate.substr(6);
        //        var currentTime = new Date(parseInt(dateString));
        //        ConveyanceSubmitMonth = currentTime.getMonth() + 1;
        //        ConveyanceSubmitYear = currentTime.getFullYear();
        //    }
        //}

    }


    if (owncarfuelval < 1) {
        isowncarfuelexist = 0;
        owncarfuelval = $("#" + idprefix + "txt" + OwnCarFuelRhCode).val();
    }
    else {
        isowncarfuelexist = 1;
        $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(owncarfuelval);
    }
    if (owncardriverval < 1) {
        isowncardriverexist = 0;
        owncardriverval = $("#" + idprefix + "txt" + OwnCarDriverRhCode).val();
    }
    else {
        isowncardriverexist = 1;
        $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(owncardriverval);
    }
    if (carleasefuelval == "") {
        carleasefuelval = $("#" + idprefix + "txt" + CarleaseFuelRhCode).val();
    }
    if (carleasedriverval == "") {
        carleasedriverval = $("#" + idprefix + "txt" + CarLeaseDriverRhCode).val();
    }
    //if (conveyanceval < 1) {
    //    isconveyanceexist = 0;
    //    conveyanceval = $("#" + idprefix + "txt" + ConveyanceRhCode).val();
    //}
    //else {
    //    isconveyanceexist = 1;
    //     $("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);
    //}


    var currentdate = new Date();
    currentmonth = currentdate.getMonth() + 1;
    currentyear = currentdate.getFullYear();
    if ($("input:radio[name=rd" + CarLeaseMainComp + "]:checked").val() == "1" && $("input:radio[name=rd" + CarLeaseMainComp + "]").is(':visible')) {
        $("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
        $("#" + idprefix + "lblTaxable" + OwnCarDriverRhCode).text(0);
        // $("#" + idprefix + "lblTaxable" + ConveyanceRhCode).text(0);

        // Modify by Manish Date 18-03-2019 
        //if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != 0 && isowncarfuelexist == 1 && owncarsubmit == true) {
        //    TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + OwnCarFuelRhCode).val());
        //}


        //if (ConveyanceSubmit == true && ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != 0 && isowncarfuelexist == 0 && $("#" + idprefix + "txt" + OwnCarFuelRhCode).is(':visible')) || ($("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != 0 && isowncardriverexist == 0 && $("#" + idprefix + "txt" + OwnCarDriverRhCode).is(':visible')))
        //{
        //    TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //}
        //if ($("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0 && isconveyanceexist == 1) {
        //    TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //}

        // Modify by Manish Date 18-03-2019 
        //if ($("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != 0 && isowncardriverexist == 1 && owncardriversubmit == true) {
        //    TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + OwnCarDriverRhCode).val());
        //}


        //if ((isowncarfuelexist == 0 && isowncardriverexist == 0) && $("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0 && isconveyanceexist == 1) {
        //    TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //}
        //if ((isowncarfuelexist == 0 && isowncardriverexist == 0) && $("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0 && isconveyanceexist == 1 && ConveyanceSubmit == true) {
        //    TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //}
        $("#" + idprefix + "txt" + OwnCarFuelRhCode).prop("disabled", true);
        if (owncarsubmit == false) {
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
            $("#" + idprefix + "lblElg" + OwnCarFuelRhCode).text(0);
        }
        else {
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(owncarfuelval);
        }

        $("#" + idprefix + "txt" + OwnCarDriverRhCode).prop("disabled", true);
        if (owncardriversubmit == false) {
            $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(0);
        }
        else {
            $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(owncardriverval);
        }
        $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", true);
        //if (ConveyanceSubmit == false) {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);           
        //}
        //else {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);            
        //}
        if (currentyear > owncarfuelsubmityear) {
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
            $("#rdcc3" + OwnCarFuelRhCode).prop("checked", true);
        }
        else if (currentyear = owncarfuelsubmityear && currentmonth > owncarfuelsubmitMonth) {
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
            $("#rdcc3" + OwnCarFuelRhCode).prop("checked", true);
        }
        if (currentyear > owncarDriversubmityear) {
            $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(0);
        }
        else if (currentyear = owncarDriversubmityear && currentmonth > owncarDriversubmitMonth) {
            $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(0);
        }
        //if (currentyear > ConveyanceSubmitYear) {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //}
        //else if (currentyear = ConveyanceSubmitYear && currentmonth > ConveyanceSubmitMonth) {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //}
    }
    else {
        //TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + OwnCarFuelRhCode).val());
        //TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + OwnCarDriverRhCode).val());
        //TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());

        iscarownedlocked = 0;
        // Modify by Manish Date 18-03-2019 
        //if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != 0 && isowncarfuelexist == 1 && owncarsubmit == true) {
        //    TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + OwnCarFuelRhCode).val());
        //}
        //if ($("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != 0 && isowncardriverexist == 1 && owncardriversubmit == true) {
        //    TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + OwnCarDriverRhCode).val());
        //}


        //if ((isowncarfuelexist == 0 && isowncardriverexist == 0) && $("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0 && isconveyanceexist == 1 && ConveyanceSubmit == true) {
        //    TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //}
        $("#" + idprefix + "lblElg" + OwnCarFuelRhCode).text(owncarfuelval);
        if (owncarsubmit == false) {
            // $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).prop("disabled", false);
        }
        else {
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).prop("disabled", true);
        }

        if (owncardriversubmit == false) {
            $("#" + idprefix + "txt" + OwnCarDriverRhCode).prop("disabled", false);
        }
        else {
            $("#" + idprefix + "txt" + OwnCarDriverRhCode).prop("disabled", true);
        }
        if (owncarsubmit == true || owncardriversubmit == true) {
            $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", true);
        }
        else {
            $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]").prop("disabled", false);
        }
        //$("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);
        //if (ConveyanceSubmit == false) {
        //   // $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).prop("disabled", false);
        //}
        //else {

        //    $("#" + idprefix + "txt" + ConveyanceRhCode).prop("disabled", true);
        //}
        $("#" + idprefix + "txt" + CarleaseFuelRhCode).val(0);
        $("#" + idprefix + "txt" + CarLeaseDriverRhCode).val(0);
        if (($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() != 0 || $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() != 0) && $("#" + idprefix + "txt" + OwnCarFuelRhCode).is(':visible')) {

            $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(0);
            //$("#" + idprefix + "lblTaxable" + ConveyanceRhCode).text(0);
            //if (currentyear >= ConveyanceSubmitYear && currentmonth > ConveyanceSubmitMonth) {
            //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
            //}
            //$("#" + idprefix + "txt" + ConveyanceRhCode).prop("disabled", true);
        }
            //else if ($("#" + idprefix + "txt" + ConveyanceRhCode).is(':visible') && ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == 0 && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() == 0)) {
        else if (($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == 0 && $("#" + idprefix + "txt" + OwnCarDriverRhCode).val() == 0)) {
            //$("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);
            //Total = Total + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
            //if ($("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0)
            // TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
            $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
            $("#" + idprefix + "lblTaxable" + OwnCarDriverRhCode).text(0);

        }
    }
     // Modify by Manish Date 18-03-2019 
   // $("#" + idprefix + "txtMiscAmount").text(TMiscAmount);
    if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == 1800) {
        $("#rdcc1" + OwnCarFuelRhCode).prop("checked", true);

    }
    else if ($("#" + idprefix + "txt" + OwnCarFuelRhCode).val() == 2400) {
        $("#rdcc2" + OwnCarFuelRhCode).prop("checked", true);
    }
    else {

        $("#rdcc3" + OwnCarFuelRhCode).prop("checked", true);

    }
    for (i = 0; i < lstRH.length; i++) {
        if (lstRH[i].RHCode != GiftRhCode) {
            if (!$("#" + idprefix + "txt" + lstRH[i].RHCode).is(':disabled')) {
                Total += parseFloat($("#" + idprefix + "txt" + lstRH[i].RHCode).val());
            }
        }
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else {
        $("#" + idprefix + "divsave").show();
    }

    // Modify by Manish Date 18-03-2019 
    //if (Total == 0) {
    //    TRemMiscAmount = 0;
    //}
    //else {
    //    TRemMiscAmount = TMiscAmount - Total;
    //}

    //$("#" + idprefix + "txtRemMiscAmount").text(TRemMiscAmount);
}
function CreateSaveData() {

    ValidateData();
    var lstRHSave = [];
    lstRHSave.length = 0;
    lstRHSave = lstRH;
    //var lstRHSave1 = $(lstRH).filter(function (idx) {
    //    return lstRH[idx].IsSubmit == false;
    //});

    // lstRHSave = lstRHSave1;
    for (j = 0; j < lstRH.length; j++) {
        for (i = 0; i < lstRHSave.length; i++) {
            if (lstRH[j].RHCode == lstRHSave[i].RHCode) {
                lstRHSave[i].Amount = parseFloat($("#" + idprefix + "lblElg" + lstRH[j].RHCode).text());
                lstRHSave[i].OptedAmount = parseFloat($("#" + idprefix + "txt" + lstRH[j].RHCode).val());//$("#" + idprefix + "lblElg" + lstRH[j].RHCode).text();
                lstRHSave[i].RemainingAmount = parseFloat($("#" + idprefix + "lblElg" + lstRH[j].RHCode).text()) - parseFloat($("#" + idprefix + "txt" + lstRH[j].RHCode).val());
                //lstRHSave[i].SubmitDate = $.parseJSON(lstRHSave[i].SubmitDate);

            }
        }
    }
    var EMPRHDetail1 = JSON.stringify(lstRHSave).replace(/\/Date\((\-?\d*)\)\//g, "\\/Date($1)\\/");
    $("#" + idprefix + "hdnEMPRHDetail").val(EMPRHDetail1);

    // Modify by Manish Date 18-03-2019 
    //var MiscAmountDetail = {
    //    "EMPCode": lstRHSave[0].EMPCode,
       
    //    "TotalMiscAmount": $("#" + idprefix + "txtMiscAmount").text(),
    //    "ToatlMiscOptedAmount": ($("#" + idprefix + "hdnOptedMiscAmount").val() == 0 ? parseFloat($("#" + idprefix + "txtMiscAmount").text()) - parseFloat($("#" + idprefix + "txtRemMiscAmount").text()) : $("#" + idprefix + "hdnOptedMiscAmount").val()),

    //    "ToatlMiscOptedAmount": parseFloat($("#" + idprefix + "txtMiscAmount").text()) - parseFloat($("#" + idprefix + "txtRemMiscAmount").text()),
    //    "RemainingMiscAmount": $("#" + idprefix + "txtRemMiscAmount").text(),
    //};
    //var MiscAmountDetailJson = JSON.stringify(MiscAmountDetail);
    //$("#" + idprefix + "hdnEMPMiscDetail").val(MiscAmountDetailJson);
    var childdetail = [];
    if ($('#' + idprefix + 'divChild').is(":visible")) {
        var isChild1Disabled = $("#" + idprefix + "txtChild1Name").prop('disabled');
        if ($("#" + idprefix + "txtChild1Name").val() != "" && isChild1Disabled == false && $('#' + idprefix + 'txtChild1Name').is(":visible")) {

            var id = $("#" + idprefix + "txtChild1ID").val()
            if (id == undefined || id == null || id == "")
                id = 0;

            var child1detail = {
                "EMPCode": lstRHSave[0].EMPCode,
                "ChildName": $("#" + idprefix + "txtChild1Name").val(),
                "ChildGender": $("#" + idprefix + "cboChild1Gender").val(),
                "ChildDOB": $("#" + idprefix + "txtChild1DOB").val(),
                "ID": id,
            }
            childdetail.push(child1detail);
        }
        var isChild2Disabled = $("#" + idprefix + "txtChild2Name").prop('disabled');
        if ($("#" + idprefix + "txtChild2Name").val() != "" && isChild2Disabled == false && $('#' + idprefix + 'txtChild2Name').is(":visible")) {

            var id = $("#" + idprefix + "txtChild2ID").val()
            if (id == undefined || id == null || id == "")
                id = 0;

            var child2detail = {
                "EMPCode": lstRHSave[0].EMPCode,
                "ChildName": $("#" + idprefix + "txtChild2Name").val(),
                "ChildGender": $("#" + idprefix + "cboChild2Gender").val(),
                "ChildDOB": $("#" + idprefix + "txtChild2DOB").val(),
                "ID": id,
            }
            childdetail.push(child2detail);
        }
        //var abc = JSON.stringify(MiscAmountDetail);    

    }
    var childdetailjson = JSON.stringify(childdetail);
    $("#" + idprefix + "hdnChildDetail").val(childdetailjson);
    var filteredMainComponent = $(lstMainComponent).filter(function (idx) {
        return lstMainComponent[idx].Description === "Car Lease";
    });

    var IsCarLeaseopt = false;
    if (filteredMainComponent.length > 0) {
        var CarLeaseMainCompId = filteredMainComponent[0].MainComponentId;
        if ($("input:radio[name=rd" + CarLeaseMainCompId + "]").is(':checked')) {
            if ($("input:radio[name=rd" + CarLeaseMainCompId + "]:checked").val() == 0) {
                IsCarLeaseopt = false;
            }
            else {
                IsCarLeaseopt = true;
            }
        }
        else {
            IsCarLeaseopt = false;
        }
        var EMPCarLeasedetail = {
            "EMPCode": lstRHSave[0].EMPCode,
            "IsCarLeaseOpted": IsCarLeaseopt,
            "CCCapacityOwnedCar": $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]:checked").val(),
        };
        EMPCarLeasedetailJson = JSON.stringify(EMPCarLeasedetail);
        $("#" + idprefix + "hdnCarLeasedetail").val(EMPCarLeasedetailJson);
    }



    $("#AlertModal").modal('hide');
    //var dataJson = { details: valJson, categoryId: 1, lineItemId: 2 };
    //var dataJson = { EMPRHDetails: EMPRHDetail1};
    //var dataJsonString = JSON.stringify(dataJson);
    //var childdetailstring = JSON.stringify(childdetailjson);
    //$.ajax({
    //    type: "POST",
    //    url: "RHDetail.aspx/SaveDetail",
    //    data: dataJsonString, childdetailstring,
    //    contentType: "application/json; charset=utf-8",
    //    dataType: "json",
    //    success: function (response) {  },
    //    failure: function (response) {
    //        $.alert(response);
    //    }
    //});
}
function ShowMessage(message, messagetype) {
    var cssclass;
    switch (messagetype) {
        case 'Success':
            cssclass = 'alert-success'
            break;
        case 'Error':
            cssclass = 'alert-danger'
            break;
        case 'Warning':
            cssclass = 'alert-warning'
            break;
        default:
            cssclass = 'alert-info'
    }
    $('#alert_container').append('<div id="alert_div" style="margin: 0 0.5%; -webkit-box-shadow: 3px 4px 6px #999;" class="alert fade in ' + cssclass + '"><a href="#" class="close" data-dismiss="alert" aria-label="close">&times;</a><strong>' + messagetype + '!</strong> <span>' + message + '</span></div>');

}
function managecarowndata() {
    // Modify by Manish Date 18-03-2019 
    //var TMiscAmount = parseFloat($("#" + idprefix + "txtMiscAmount").text());
    //var TRemMiscAmount = parseFloat($("#" + idprefix + "txtRemMiscAmount").text());
    //var TOptedMiscAmount = parseFloat($("#" + idprefix + "hdnOptedMiscAmount").val());
    var Total = 0;
    var owncarsubmit = false; var owncardriversubmit = false; var owncarfuelsubmitMonth = 0; var currentmonth; var owncarfuelsubmityear = 0; var currentyear; var owncarDriversubmitMonth = 0; var owncarDriversubmityear = 0;
    var ConveyanceSubmitMonth = 0; var ConveyanceSubmitYear = 0; var ConveyanceSubmit = false; var isowncarfuelexist = 0; var isowncardriverexist = 0; var isconveyanceexist = 0; owncarfuelval = -1; owncardriverval = -1; conveyanceval = -1;
    for (i = 0; i < lstRH.length; i++) {
        if (lstRH[i].RHCode == OwnCarFuelRhCode) {
            owncarfuelval = lstRH[i].OptedAmount;
            owncarsubmit = lstRH[i].IsSubmit;
            if (lstRH[i].IsSubmit == true) {
                var dateString = lstRH[i].SubmitDate.substr(6);
                var currentTime = new Date(parseInt(dateString));
                owncarfuelsubmitMonth = currentTime.getMonth() + 1;
                owncarfuelsubmityear = currentTime.getFullYear();
            }
        }
        else if (lstRH[i].RHCode == OwnCarDriverRhCode) {
            owncardriverval = lstRH[i].OptedAmount;
            owncardriversubmit = lstRH[i].IsSubmit;
            if (lstRH[i].IsSubmit == true) {
                var dateString = lstRH[i].SubmitDate.substr(6);
                var currentTime = new Date(parseInt(dateString));
                owncarDriversubmitMonth = currentTime.getMonth() + 1;
                owncarDriversubmityear = currentTime.getFullYear();
            }
        }
        //else if (lstRH[i].RHCode == ConveyanceRhCode) {            
        //    conveyanceval = lstRH[i].OptedAmount;
        //    ConveyanceSubmit = lstRH[i].IsSubmit;
        //    if (lstRH[i].IsSubmit == true) {
        //        var dateString = lstRH[i].SubmitDate.substr(6);
        //        var currentTime = new Date(parseInt(dateString));
        //        ConveyanceSubmitMonth = currentTime.getMonth() + 1;
        //        ConveyanceSubmitYear = currentTime.getFullYear();
        //    }
        //}
    }
    if (owncarfuelval < 1) {
        isowncarfuelexist = 0;
        owncarfuelval = $("#" + idprefix + "txt" + OwnCarFuelRhCode).val();
    }
    else if (owncarfuelval > 0 && $("input:radio[name=rdcc" + OwnCarFuelRhCode + "]:checked").val() == 0) {
        isowncarfuelexist = 1;
        $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(0);
    }
    else {
        isowncarfuelexist = 1;
        $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(owncarfuelval);
    }
    if (owncardriverval < 1) {
        isowncardriverexist = 0;
        owncardriverval = $("#" + idprefix + "txt" + OwnCarDriverRhCode).val();
    }
    else {
        isowncardriverexist = 1;
        $("#" + idprefix + "txt" + OwnCarDriverRhCode).val(owncardriverval);
    }
    //if (conveyanceval < 1) {
    //    isconveyanceexist = 0;
    //    conveyanceval = $("#" + idprefix + "txt" + ConveyanceRhCode).val();
    //}
    //else {
    //    isconveyanceexist = 1;
    //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);
    //    //if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]:checked").val() != "0") {            
    //    //    conveyanceval = 0;
    //    //}
    //    //else {            
    //    //    conveyanceval = $("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);
    //    //}
    //}
    //for (i = 0; i < lstRH.length; i++) {        
    //    if (lstRH[i].RHCode != GiftRhCode) {
    //        if (!$("#" + idprefix + "txt" + lstRH[i].RHCode).is(':disabled')) {
    //            if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]:checked").val() != "0" && lstRH[i].RHCode == ConveyanceRhCode)
    //            {
    //                Total += parseFloat(conveyanceval);
    //            }
    //            else
    //            {
    //                Total += parseFloat($("#" + idprefix + "txt" + lstRH[i].RHCode).val());
    //            }
    //        }
    //    }
    //}
    var currentdate = new Date();
    currentmonth = currentdate.getMonth() + 1;
    currentyear = currentdate.getFullYear();


    if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]:checked").val() != "0") {

        //$("#" + idprefix + "lblTaxable" + ConveyanceRhCode).text(0);
        //if ((isowncarfuelexist == 0 && isowncardriverexist == 0) && $("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0 && isconveyanceexist == 1) {
        //    TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //}
        //if ($("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0 && isconveyanceexist == 1 && iscarownedlocked == 0 && ConveyanceSubmit==true && (isowncarfuelexist == 0 && isowncardriverexist == 0)) {
        //    TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //    iscarownedlocked = 1;
        //}
        //if ($("#" + idprefix + "txt" + ConveyanceRhCode).val() != 0 && isconveyanceexist == 1) {
        //    TMiscAmount = TMiscAmount + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //    iscarownedlocked = 1;
        //}
        //if (ConveyanceSubmit == false) {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //}
        if ($("input:radio[name=rdcc" + OwnCarFuelRhCode + "]:checked").val() == 1800) {
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(1800);
        }
        else {
            $("#" + idprefix + "txt" + OwnCarFuelRhCode).val(2400);
        }
        //else {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);
        //}
        //if (ConveyanceSubmitYear!=0 && currentyear >= ConveyanceSubmitYear && currentmonth > ConveyanceSubmitMonth) {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //}
        //if (currentyear > ConveyanceSubmitYear) {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //}
        //else if (currentyear = ConveyanceSubmitYear && currentmonth > ConveyanceSubmitMonth) {
        //    $("#" + idprefix + "txt" + ConveyanceRhCode).val(0);
        //}
    }
    else {
        // $("#" + idprefix + "txt" + ConveyanceRhCode).val(conveyanceval);
        //Total = Total + parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());

        //if ((isowncarfuelexist == 0 && isowncardriverexist == 0) && isconveyanceexist == 1 && ConveyanceSubmit == true)
        //{
        //    TMiscAmount = TMiscAmount - parseFloat($("#" + idprefix + "txt" + ConveyanceRhCode).val());
        //}
        // 
        $("#" + idprefix + "lblTaxable" + CarleaseFuelRhCode).text(0);
        $("#" + idprefix + "lblTaxable" + CarLeaseDriverRhCode).text(0);
        $("#" + idprefix + "lblTaxable" + OwnCarFuelRhCode).text(0);
        $("#" + idprefix + "lblTaxable" + OwnCarDriverRhCode).text(0);
        iscarownedlocked = 0;
    }

    // Modify by Manish Date 18-03-2019 
   // $("#" + idprefix + "txtMiscAmount").text(TMiscAmount);
    for (i = 0; i < lstRH.length; i++) {
        if (lstRH[i].RHCode != GiftRhCode) {
            if (!$("#" + idprefix + "txt" + lstRH[i].RHCode).is(':disabled')) {
                Total += parseFloat($("#" + idprefix + "txt" + lstRH[i].RHCode).val());
            }
        }
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() == 0 && !$("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() != 0 && $("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else if (Total < 1 && ($("#" + idprefix + "txt" + GiftRhCode).val() != 0 && $("#" + idprefix + "txt" + GiftRhCode).is(':disabled')) && ($("#" + idprefix + "txt" + NPSEmployeeRHCode).val() == 0 && !$("#" + idprefix + "txt" + NPSEmployeeRHCode).is(':disabled'))) {
        $("#" + idprefix + "divsave").hide();
    }
    else {
        $("#" + idprefix + "divsave").show();
    }
    // Modify by Manish Date 18-03-2019 
    //if (Total == 0) {
    //    TRemMiscAmount = 0;
    //}
    //else {
    //    TRemMiscAmount = TMiscAmount - Total;
    //}
    //$("#" + idprefix + "txtRemMiscAmount").text(TRemMiscAmount);

}
$("#btsub").click(function () {
    if((validateRHData() == true)) {
        $("#AlertModal").modal({ backdrop: 'static', keyboard: false });
    }
});