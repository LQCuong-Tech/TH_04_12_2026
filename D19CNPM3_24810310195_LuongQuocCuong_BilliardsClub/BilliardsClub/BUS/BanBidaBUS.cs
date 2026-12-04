using System.Collections.Generic;
using BilliardsClub.DAL;
using BilliardsClub.DTO;

namespace BilliardsClub.BUS
{
    public class BanBidaBUS
    {
        private readonly BanBidaDAL _dal = new BanBidaDAL();

        public List<BanBidaDTO> GetDanhSachBan() => _dal.GetDanhSachBan();

        public bool CapNhatTrangThaiBan(int maBan, string trangThai) => _dal.CapNhatTrangThaiBan(maBan, trangThai);
    }
}