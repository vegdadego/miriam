namespace mirian.Api.Services.Contracts;

public interface ICdtos
{
    // ejercicio1
    int GetCountZero(int[,] Array);

    // ejercicico2
    bool CheckMagic(int[,] Matrix);
    // ejercico3
    int OperacionMatrix(int[,] Matrix1, int[,] Matrix2);

    // ejercicio4
    int GebericMatrix(int[,] GenMatrix);

    // ejercioci5
    int RandoMatrixProm();

    // ejercio6
    int AnalizyBought();

    // ejercicio7
    double AnalizyGrades();
}