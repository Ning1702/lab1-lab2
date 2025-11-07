using System;
using thuchanh1.Models;

namespace thuchanh1.Models
{
    public class Student
    {
        public int Id { get; set; }                   
        public string? Name { get; set; }             
        public string? Email { get; set; }            
        public string? Password { get; set; }        
        public Branch? Branch { get; set; }            
        public Gender? Gender { get; set; }         
        public bool IsRegular { get; set; }           
        public string? Address { get; set; }     
        public DateTime DateOfBirth { get; set; }
        public string? AvatarPath { get; set; }

    }
}
