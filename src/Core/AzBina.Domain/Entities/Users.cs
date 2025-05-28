using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzBina.Domain.Entities;

public class Users
{
    public int Id { get; set; }
    public string Name { get; set; }
    public string Phone_Number { get; set; }
    public string Email { get; set; }
    public bool is_agent { get; set; }
    public DateTime CreatedAt { get; set; }
}
