using System;
using System.Collections.Generic;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class MenuDichVuBUS
    {
        private readonly MenuDichVuDAL _dal = new MenuDichVuDAL();

        public List<MenuDichVuDTO> GetDanhSachMenu() => _dal.GetDanhSachMenu();

        public bool ThemDichVu(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new Exception("Tên dịch vụ không được để trống!");
            if (dv.DonGia < 0 || dv.TonKho < 0)
                throw new Exception("Đơn giá và tồn kho không được âm!");
            return _dal.ThemDichVu(dv);
        }

        public bool CapNhatDichVu(MenuDichVuDTO dv)
        {
            if (string.IsNullOrWhiteSpace(dv.TenDV))
                throw new Exception("Tên dịch vụ không được để trống!");
            return _dal.CapNhatDichVu(dv);
        }

        public bool XoaDichVu(int maDV) => _dal.XoaDichVu(maDV);
    }
}