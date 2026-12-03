using UnityEngine;
using TMPro;
public class FibonacciKeycode: MonoBehaviour 
{
    
    public TextMeshProUGUI textoNumero1;     
    public TextMeshProUGUI textoNumero2;   
    public TextMeshProUGUI textoNumero3;
    public TextMeshProUGUI textoNumero4; 
    
   
    private int[] codigoPuerta = new int[4]; // 4 slots para los 4 números
    
    // Este es el limite para no pasarse de largo cuando haya números grandes
    
    public int limiteFibonacci = 10; 

   
    void Start()
    {
        HacerCodigoFibonacci(); 
        MostrarEnLosTextos(); 
    }

    
    void HacerCodigoFibonacci()
    {
       
        int[] fibonacciNormal = new int[limiteFibonacci + 1];
        
       
        fibonacciNormal[0] = 0; 
        fibonacciNormal[1] = 1;
        
        
        for (int i = 2; i <= limiteFibonacci; i++)
        {
           
            fibonacciNormal[i] = fibonacciNormal[i-1] + fibonacciNormal[i-2];
            
           
        }
        
        // Aquí va lo de duplicar y que sean de UN dígito (0 al 9)
        System.Collections.Generic.List<int> numerosBuenos = new System.Collections.Generic.List<int>();
        

        for (int i = 0; i <= limiteFibonacci; i++)
        {
            int numeroDuplicado = fibonacciNormal[i] * 2; // aquí se duplica
            
            // Si es menor que 10, es de un dígito
            if (numeroDuplicado < 10)
            {
                numerosBuenos.Add(numeroDuplicado); 
            }
            else
            {
                // Si ya es 10 o más, ya no sería de un dígito
                break; 
            }
        }
        
        // Aquí se llena con el código de 4 dígitos aleatoriamente
        for (int i = 0; i < 4; i++)
        {
            
            int indiceAleatorio = Random.Range(0, numerosBuenos.Count);
            
         
            codigoPuerta[i] = numerosBuenos[indiceAleatorio];
        }
        
        Debug.Log("El código es: " + codigoPuerta[0] + codigoPuerta[1] + codigoPuerta[2] + codigoPuerta[3]);
    }

    void MostrarEnLosTextos()
    {
        textoNumero1.text = codigoPuerta[0].ToString(); // primer dígito
        textoNumero2.text = codigoPuerta[1].ToString(); // segundo dígito
        textoNumero3.text = codigoPuerta[2].ToString(); // tercer dígito
        textoNumero4.text = codigoPuerta[3].ToString(); // cuarto dígito
    }
}