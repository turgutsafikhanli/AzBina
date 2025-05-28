using System;
using System.Collections.Generic;
using System.Linq;
using System.Text;
using System.Threading.Tasks;

namespace AzBina.Domain.Entities;

public class Favorites
{
    public int Id { get; set; }
    public int User_Id { get; set; }
    public int Ads_Id { get; set; }
}
