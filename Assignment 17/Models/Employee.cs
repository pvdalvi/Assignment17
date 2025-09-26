namespace Assignment_17.Models
{
    public class Employee
    {
        public int Id { get; set; }               // Auto-incrementing primary key
        public string? FullName { get; set; }     // Employee full name
        public string? Department { get; set; }   // Department name
    }
}