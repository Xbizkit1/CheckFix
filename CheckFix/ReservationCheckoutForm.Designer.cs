#nullable disable
namespace CheckFix
{
    partial class ReservationCheckoutForm
    {
        private void InitializeComponent()
        {
            this.SuspendLayout();
            this.Name = "ReservationCheckoutForm";
            ConfigureFeaturePreview("Reservation records", "Legacy lending records are retained only for existing database compatibility.", "View requests", "Review status", "Close", "Request", "Part SKU", "Status", "Pickup", "Return", "Quantity");
            this.ResumeLayout(false);
        }
    }
}

