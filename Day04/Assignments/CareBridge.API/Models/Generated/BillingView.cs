using System;
using System.Collections.Generic;

namespace CareBridge.EFCoreDemo.Models.Generated;

public partial class BillingView
{
    public int DiagnosisId { get; set; }

    public int EncounterId { get; set; }

    public int ClaimId { get; set; }

    public decimal BilledAmount { get; set; }
}
