using System;
using System.Collections.Generic;

namespace WebApiEfCore.Models;

public partial class Employee
{
    public int Eid { get; set; }

    public string? Ename { get; set; }

    public decimal? Salary { get; set; }
}
