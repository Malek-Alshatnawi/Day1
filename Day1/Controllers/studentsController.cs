using Day1.Models;
using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;

namespace Day1.Controllers
{
    [Route("api/[controller]")]
    [ApiController]
    public class studentsController : ControllerBase
    {
        ITItContext db;
        public studentsController(ITItContext db)
        {
            this.db = db;
        }

        [HttpGet]
        public List<student> getall()
        {
            return db.students.ToList();
        }


        [HttpGet("{id}")]
        public ActionResult GetStudentById(int id)
        {
            student s = db.students.Find(id);
            if (s == null) return NotFound();
            else return Ok(s);

        }


        [HttpGet("/[controller]/Api/GetStudentByName{name}")]
        public ActionResult GetStudentByName(String name)
        {
            student s = db.students.FirstOrDefault(n => n.Name == name);
            if (s == null) return NotFound();
            else
                return Ok(s);
        }

        [HttpPost]
        public ActionResult AddStudent(student s)
        { 
            if(s==null) return BadRequest("Please Enter a valid Name");

            if(!ModelState.IsValid) return BadRequest("Please Enter a valid Name");

            db.students.Add(s);
            db.SaveChanges();
            return Created ("Created Successfully Thanks",s);
            //return CreatedAtAction("GetStudentById", new { id = s.ID }, s); This wil return the whole objet in addition to the path url for the "GetStudentById" APi in the response location field it could be helpful the front-end developer

        }

         
        [HttpPut("{id}")]
        public ActionResult EditSpecificCutomerDetailes (student s, int id)
        {
            var studentage = db.students.FirstOrDefault(x => x.ID == id);
            if (studentage.age < 18) return BadRequest("The mentioned studet is less than 18 which is not allowed to update his/her data ");
            if (s == null) return BadRequest();
            if (!ModelState.IsValid) return BadRequest();
            if (s.ID != id) return BadRequest("The prvoded id doesn't match the id in your student");
            //db.students.Update(s);
            var studentfromdb = db.students.FirstOrDefault(a => a.ID == id);
            if (studentfromdb == null)
                return NotFound("Student not found");
            studentfromdb.Name = s.Name;
            db.SaveChanges();
            //return NoContent();
            return Ok("Your data has been updated successfully, thanks");

        }


        [HttpDelete("/Students/API/DeleteStudent")]
        public ActionResult DeleteStudent (int id)
        {
            if (id == null) return BadRequest("the id is null !!");
            var checkstudent = db.students.FirstOrDefault(x => x.ID == id);
            if (checkstudent.address == "Zarqa") return BadRequest(checkstudent.Name+"'s city is"+ checkstudent.address + "Which is not allowed to remove");
            if (checkstudent == null) return NotFound("the provided student id is not exist !");
            if (!ModelState.IsValid) return BadRequest(ModelState);
            else
                db.students.Remove(checkstudent);
            db.SaveChanges();
            return Ok("THe student removed successfully");


        }


    }
}
