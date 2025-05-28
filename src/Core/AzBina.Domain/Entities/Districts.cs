using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzBina.Domain.Entities;

public class Districts
{
    public int Id { get; set; }
    public string Name { get; set; }
    public int City_Id { get; set; }
}
