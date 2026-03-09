using Microsoft.EntityFrameworkCore;

namespace EFCOREPRACTICE.Models {

  public class Course {
     public int Id {get; set;}
     public string Title {get; set;}
     public int Credits {get; set;}

     public ICollection<Enrollment> Enrollments = new List<Enrollment>();
  }
}

// Enrollment is a junction table here.

