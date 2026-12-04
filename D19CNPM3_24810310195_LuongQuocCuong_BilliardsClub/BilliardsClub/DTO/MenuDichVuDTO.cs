namespace BilliardsClub.DTO
{
    public class MenuDichVuDTO
    {
        public int MaDV { get; set; }
        public string TenDV { get; set; }
        public string LoaiDV { get; set; }
        public decimal DonGia { get; set; }
        public int TonKho { get; set; }

        public string HienThiCombo
        {
            get
            {
                string tonText = LoaiDV == "Phụ kiện" ? "Không trừ kho" : $"Tồn: {TonKho}";
                return $"{TenDV} - {DonGia:N0}đ ({tonText})";
            }
        }
    }
}