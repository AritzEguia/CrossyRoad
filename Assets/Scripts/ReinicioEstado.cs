using UnityEngine;

public class ReinicioEstado : MonoBehaviour
{
     public static void ReiniciarTodo()
     { 
        Lava.valorTurno = false;

        Suelo.contador = 0;
     }
}
