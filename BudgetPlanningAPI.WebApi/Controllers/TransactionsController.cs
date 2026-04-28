using BudgetPlanningAPI.BLL;
using System;
using System.Collections.Generic;
using System.Linq;
using System.Web;
using System.Web.Http;
using BudgetPlanningAPI.DAL.Models;
using System.IO;
using System.Net.Http;
using System.Threading.Tasks;


namespace BudgetPlanningAPI.WebApi.Controllers
{
    [RoutePrefix("api/transactions")]
    public class TransactionsController : ApiController
    {
        private readonly TransactionService _service;

        public TransactionsController()
        {
            _service = new TransactionService();
        }

        // GET: api/transactions
        [HttpGet]
        [Route("")]
        public IHttpActionResult GetAll()
        {
            var transactions = _service.GetAll();
            return Ok(transactions);
        }

        // GET: api/transactions/{id}
        [HttpGet]
        [Route("{id:int}")]
        public IHttpActionResult Get(int id)
        {
            var transaction = _service.Get(id);
            if (transaction == null)
                return NotFound();

            return Ok(transaction);
        }

        // POST: api/transactions
        [HttpPost]
        [Route("")]
        public IHttpActionResult Post([FromBody] Transaction transaction)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            _service.Add(transaction);
            return Ok(transaction);
        }

        // PUT: api/transactions/{id}
        [HttpPut]
        [Route("{id:int}")]
        public IHttpActionResult Put(int id, [FromBody] Transaction transaction)
        {
            if (!ModelState.IsValid)
                return BadRequest(ModelState);

            transaction.Id = id;
            _service.Update(transaction);
            return Ok(transaction);
        }

        // DELETE: api/transactions/{id}
        [HttpDelete]
        [Route("{id:int}")]
        public IHttpActionResult Delete(int id)
        {
            _service.Delete(id);
            return Ok();
        }
        // upload: api/transactions/upload
        [HttpPost]
        [Route("upload")]
        public async Task<IHttpActionResult> UploadFile()
        {
            if (!Request.Content.IsMimeMultipartContent())
                return BadRequest("Unsupported media type");

            var root = HttpContext.Current.Server.MapPath("~/Uploads");
            Directory.CreateDirectory(root); // Ensure folder exists

            var provider = new MultipartFormDataStreamProvider(root);
            await Request.Content.ReadAsMultipartAsync(provider);

            foreach (var fileData in provider.FileData)
            {
                var fileName = Path.GetFileName(fileData.Headers.ContentDisposition.FileName.Trim('\"'));
                var fullPath = Path.Combine(root, fileName);
                File.Move(fileData.LocalFileName, fullPath);

                // Save file info to database
                using (var db = new BudgetContext())
                {
                    var fileRecord = new UploadedFile
                    {
                        FileName = fileName,
                        FilePath = "/Uploads/" + fileName,
                        UploadedAt = DateTime.Now
                    };
                    db.UploadedFiles.Add(fileRecord);
                    db.SaveChanges();
                }
            }

            return Ok("File uploaded and saved to database.");
        }

        //summary reports
        [HttpGet]
        [Route("report/monthly-summary")]
        public IHttpActionResult GetMonthlySummary()
        {
            var summary = _service.GetMonthlySummary();
            return Ok(summary);
        }

        [HttpGet]
        [Route("report/category-summary")]
        public IHttpActionResult GetCategoryWiseSummary()
        {
            var summary = _service.GetCategoryWiseSummary();
            return Ok(summary);
        }


    }

}