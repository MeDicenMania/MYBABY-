using UnityEngine;

public class PlayerScore : MonoBehaviour
{
    public static int Puntos;                 

    public int scoreCount => Puntos;          

    public bool addPoint(int points)
    {
        Puntos += points;
        return true;
    }

    public static void ReiniciarPuntos() => Puntos = 0;



}
