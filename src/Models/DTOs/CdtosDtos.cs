namespace mirian.Api.Models.DTOs;

public class Ejecis
{
    // ejercicio 1
    public int[,] MatrizOrigin { get; set; } = new int[0, 0];
    public List<int> ZeroCount { get; set; } = new List<int>();

    // ejercico2
    public bool IsMagic { get; set; }
    public int? ConstMag { get; set; }

    // ejercico3
    public int OperacionResult { get; set; }

    // ejercico4
    public int GebericMatrix { get; set; }
    // ejercico5
    public int[,] RandomMatrix { get; set; } = new int[0, 0];
    public int RandomMatrixAverage { get; set; }
    // ejercico6
    public int BoughtTotal { get; set; }
    // ejercico7
    public int GradesAverage { get; set; }
    public List<double> Grades { get; set; } = new List<double>();
}