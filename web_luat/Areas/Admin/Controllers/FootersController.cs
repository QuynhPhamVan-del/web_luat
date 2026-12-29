using System;
using System.Data.Entity.Migrations;
using System.Linq;
using System.Web.Mvc;
using web_luat.Models;

namespace web_luat.Areas.Admin.Controllers
{
    [AdminAuthorize]
    public class FootersController : Controller
    {
        dbcontext db = new dbcontext();

        // GET: Admin/Footers
        public ActionResult Index()
        {
            var list = db.tbl_Footer.ToList();
            return View(list);
        }

        // GET: Admin/Footers/Edit/5
        public PartialViewResult Edit(int? id)
        {
            tbl_Footer footer = db.tbl_Footer.Find(id);
            return PartialView(footer);
        }

        [HttpPost]
        public JsonResult Edit([Bind(Include = "Id,Logo,TenCongTy,SoLogan,DiaChi,DienThoai,LinkMap,LinkFace,LinkZalo")] tbl_Footer footer)
        {
            try
            {
                var f = Request.Files["file"];
                if (string.IsNullOrEmpty(footer.TenCongTy))
                {
                    return Json(new { status = false, message = "Tên công ty không được để trống." }, JsonRequestBehavior.AllowGet);
                }

                if (f != null && f.ContentLength > 0)
                {
                    if (!string.IsNullOrEmpty(footer.Logo))
                    {
                        string oldPath = Server.MapPath("~" + footer.Logo);
                        if (System.IO.File.Exists(oldPath))
                        {
                            System.IO.File.Delete(oldPath);
                        }
                    }

                    string FileName = System.IO.Path.GetFileName(DateTime.Now.ToString("ddMMyyyyhhmmss") + f.FileName);
                    string UploadPath = Server.MapPath("~/Upload/Footer/" + FileName);

                    // Tự động tạo thư mục nếu chưa tồn tại
                    string directory = Server.MapPath("~/Upload/Footer/");
                    if (!System.IO.Directory.Exists(directory))
                    {
                        System.IO.Directory.CreateDirectory(directory);
                    }

                    f.SaveAs(UploadPath);
                    footer.Logo = "/Upload/Footer/" + FileName;
                }

                db.tbl_Footer.AddOrUpdate(footer);
                db.SaveChanges();

                tbl_Log a = new tbl_Log();
                a.MoTa = "Sửa thông tin footer";
                a.Controller = "Footers";
                a.Action = "Edit";
                a.NgayThucHien = DateTime.Now;
                a.IdUser = Convert.ToInt32(Session["Id"].ToString());
                db.tbl_Log.Add(a);
                db.SaveChanges();

                return Json(new { status = true, message = "Cập nhật dữ liệu thành công" }, JsonRequestBehavior.AllowGet);
            }
            catch (Exception ex)
            {
                return Json(new { status = false, message = "Lỗi dữ liệu" }, JsonRequestBehavior.AllowGet);
            }
        }

        protected override void Dispose(bool disposing)
        {
            if (disposing)
            {
                db.Dispose();
            }
            base.Dispose(disposing);
        }
    }
}