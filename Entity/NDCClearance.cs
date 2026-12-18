using System;

namespace Entity
{
    public class NDCClearance
    {
        // For No Dues Certificate Initiator And Clearnace
        public int NDCInitiatorID { get; set; }

        // For No Dues Certificate Clearnace
        public string DirectReporteesEmployeeCode { get; set; }
        public string DirectReporteesEmployeeName { get; set; }

        // For Site Or Factory Accounts
        public string SFASalaryTravelAdvance { get; set; }
        public string SFASalaryTravelAdvanceName { get; set; }
        public decimal SFASalaryTravelAdvanceAmount { get; set; }

        public string SFAOpenUnsettledPOAdvances { get; set; }
        public decimal SFAOpenUnsettledPOAdvancesAmount { get; set; }
        public string SFAOpenUnsettledPOAdvancesName { get; set; }

        // Corporate Administration
        public string CorpAdmVehicle { get; set; }
        public decimal CorpAdmVehicleAmount { get; set; }
        public string CorpAdmVehicleName { get; set; }

        public string CorpAdmResidentialFacilities { get; set; }
        public decimal CorpAdmResidentialFacilitiesAmount { get; set; }
        public string CorpAdmResidentialFacilitiesName { get; set; }

        public string CorpAdmTelephoneMobile { get; set; }
        public decimal CorpAdmTelephoneMobileAmount { get; set; }
        public string CorpAdmTelephoneMobileName { get; set; }

        public string CorpAdmStationary { get; set; }
        public decimal CorpAdmStationaryAmount { get; set; }
        public string CorpAdmStationaryName { get; set; }

        // CTD
        public string CTDVisaCorporateCreditCard { get; set; }
        public decimal CTDVisaCorporateCreditCardAmount { get; set; }
        public string CTDVisaCorporateCreditCardName { get; set; }

        public string CTDTravelClearance { get; set; }
        public decimal CTDTravelClearanceAmount { get; set; }
        public string CTDTravelClearanceName { get; set; }

        // Corporate HR
        public string CHBiometricPunchIDCard { get; set; }
        public decimal CHBiometricPunchIDCardAmount { get; set; }
        public string CHBiometricPunchIDCardName { get; set; }

        // Corporate Account
        public string CorpAccSalaryTravelAdvanceLoan { get; set; }
        public decimal CorpAccSalaryTravelAdvanceLoanAmount { get; set; }
        public string CorpAccSalaryTravelAdvanceLoanName { get; set; }

        public string CorpAccActualInvestProofForITax { get; set; }
        public decimal CorpAccActualInvestProofForITaxAmount { get; set; }
        public string CorpAccActualInvestProofForITaxName { get; set; }

        public string CorpAccReimbPayableTaxable { get; set; }
        public decimal CorpAccReimbPayableTaxableAmount { get; set; }
        public string CorpAccReimbPayableTaxableName { get; set; }

        public string CorpAccReimbPayableNonTaxable { get; set; }
        public decimal CorpAccReimbPayableNonTaxableAmount { get; set; }
        public string CorpAccReimbPayableNonTaxableName { get; set; }

        public string CorpAccOpenUnsettledPOAdvances { get; set; }
        public decimal CorpAccOpenUnsettledPOAdvancesAmount { get; set; }
        public string CorpAccOpenUnsettledPOAdvancesName { get; set; }

        // CLC
        public string CLCCdBooks { get; set; }
        public decimal CLCCdBooksAmount { get; set; }
        public string CLCCdBooksName { get; set; }

        // Return Of IT Assets
        public string ROITAssDesktopLaptopWorkStation { get; set; }
        public decimal ROITAssDesktopLaptopWorkStationAmount { get; set; }
        public string ROITAssDesktopLaptopWorkStationName { get; set; }

        public string ROITAssPenDriveCameraBlackberry { get; set; }
        public decimal ROITAssPenDriveCameraBlackberryAmount { get; set; }
        public string ROITAssPenDriveCameraBlackberryName { get; set; }

        // De - Activation Of IDs & Access
        public string DAOIDAccessDomainEmailMobile { get; set; }
        public decimal DAOIDAccessDomainEmailMobileAmount { get; set; }
        public string DAOIDAccessDomainEmailMobileName { get; set; }

        public string DAOIDAccessSAPPortalDashBoardOtherApplications { get; set; }
        public decimal DAOIDAccessSAPPortalDashBoardOtherApplicationsAmount { get; set; }
        public string DAOIDAccessSAPPortalDashBoardOtherApplicationsName { get; set; }

        public string DAOIDAccessTelephone { get; set; }
        public decimal DAOIDAccessTelephoneAmount { get; set; }
        public string DAOIDAccessTelephoneName { get; set; }

        // Infosec Clearance
        public string InfosecClearance { get; set; }
        public decimal InfosecClearanceAmount { get; set; }
        public string InfosecClearanceName { get; set; }
    }
}