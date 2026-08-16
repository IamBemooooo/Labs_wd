using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.Rendering;
using Microsoft.EntityFrameworkCore;
using Labs.Data;
using Labs.Models;

namespace Labs.Controllers
{
    public class LearnerController : Controller
    {
        private SchoolContext db;
        //khai báo biến toàn cục pageSize
        private int pageSize = 3;
        public LearnerController(SchoolContext context)
        {
            db = context;
        }
        public IActionResult Index(int? mid)
        {
            var learners = (IQueryable<Learner>)db.Learners.Include(m => m.Major);
            if (mid != null)
            {
                learners = db.Learners
                    .Where(l => l.MajorID == mid)
                    .Include(m => m.Major);
            }
            //tính số trang
            int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);
            //trả số trang về view để hiển thị nav-trang
            ViewBag.pageNum = pageNum;
            //trang hiện tại luôn là trang 1 khi mới vào Index
            ViewBag.currentPage = 1;
            //lấy dữ liệu trang đầu
            var result = learners.Take(pageSize).ToList();
            return View(result);
        }

        //lọc Learner theo MajorID, trả về PartialView để load bằng AJAX
        public IActionResult LearnerByMajorID(int? mid)
        {
            var query = db.Learners.Include(m => m.Major).AsQueryable();
            if (mid != null)
            {
                query = query.Where(l => l.MajorID == mid);
            }
            var learners = query.ToList();
            return PartialView("LearnerTable", learners);
        }

        //phân trang kết hợp lọc theo ngành và tìm kiếm theo tên
        public IActionResult LearnerFilter(int? mid, string? keyword, int? pageIndex)
        {
            //lấy toàn bộ learners trong dbset chuyển về IQueryable<Learner> để query
            var learners = (IQueryable<Learner>)db.Learners;
            //lấy chỉ số trang, nếu chỉ số trang null thì gán ngầm định bằng 1
            int page = (int)(pageIndex == null || pageIndex <= 0 ? 1 : pageIndex);
            //nếu có mid thì lọc learner theo mid (chuyên ngành)
            if (mid != null)
            {
                //lọc
                learners = learners.Where(l => l.MajorID == mid);
                //gửi mid về view để ghi lại trên nav-phân trang
                ViewBag.mid = mid;
            }
            //nếu có keyword thì tìm kiếm theo tên
            if (!string.IsNullOrEmpty(keyword))
            {
                //tìm kiếm
                learners = learners.Where(l => l.FirstMidName != null
                    && l.FirstMidName.ToLower().Contains(keyword.ToLower()));
                //gửi keyword về view để ghi lại trên nav-phân trang
                ViewBag.keyword = keyword;
            }
            //tính số trang
            int pageNum = (int)Math.Ceiling(learners.Count() / (float)pageSize);
            //gửi số trang về view để hiển thị nav-trang
            ViewBag.pageNum = pageNum;
            //gửi trang hiện tại về view để tô màu phân biệt trên nav-phân trang
            ViewBag.currentPage = page;
            //chọn dữ liệu trong trang hiện tại
            var result = learners.Skip(pageSize * (page - 1))
                .Take(pageSize).Include(m => m.Major).ToList();
            return PartialView("LearnerTable", result);
        }

        //thêm 2 action create
        public IActionResult Create()
        {
            ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName");
            return View();
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Create([Bind("FirstMidName,LastName,MajorID,EnrollmentDate")] Learner learner)
        {
            if (ModelState.IsValid)
            {
                db.Learners.Add(learner);
                db.SaveChanges();
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MajorID = new SelectList(db.Majors, "MajorID", "MajorName");
            return View();
        }

        //thêm 2 action edit
        public IActionResult Edit(int id)
        {
            var learner = db.Learners.Find(id);
            if (learner == null)
            {
                return NotFound();
            }
            ViewBag.MajorId = new SelectList(db.Majors, "MajorID", "MajorName", learner.MajorID);
            return View(learner);
        }
        [HttpPost]
        [ValidateAntiForgeryToken]
        public IActionResult Edit(int id,
            [Bind("LearnerID,FirstMidName,LastName,MajorID,EnrollmentDate")] Learner learner)
        {
            if (id != learner.LearnerID)
            {
                return NotFound();
            }
            if (ModelState.IsValid)
            {
                try
                {
                    db.Update(learner);
                    db.SaveChanges();
                }
                catch (DbUpdateConcurrencyException)
                {
                    if (!LearnerExists(learner.LearnerID))
                    {
                        return NotFound();
                    }
                    else
                    {
                        throw;
                    }
                }
                return RedirectToAction(nameof(Index));
            }
            ViewBag.MajorId = new SelectList(db.Majors, "MajorID", "MajorName", learner.MajorID);
            return View(learner);
        }
        private bool LearnerExists(int id)
        {
            return (db.Learners?.Any(e => e.LearnerID == id)).GetValueOrDefault();
        }

        //thêm 2 action delete
        public IActionResult Delete(int id)
        {
            var learner = db.Learners.Include(l => l.Major)
                .Include(e => e.Enrollments)
                .FirstOrDefault(m => m.LearnerID == id);
            if (learner == null)
            {
                return NotFound();
            }
            if (learner.Enrollments.Count() > 0)
            {
                return Content("This learner has some enrollments, can't delete!");
            }
            return View(learner);
        }

        // POST: Learner/Delete/5
        [HttpPost, ActionName("Delete")]
        [ValidateAntiForgeryToken]
        public IActionResult DeleteConfirmed(int id)
        {
            if (db.Learners == null)
            {
                return Problem("Entity set 'Learners' is null.");
            }
            var learner = db.Learners.Find(id);
            if (learner != null)
            {
                db.Learners.Remove(learner);
            }
            db.SaveChanges();
            return RedirectToAction(nameof(Index));
        }
    }
}
