using System;
using UnityEngine.Assertions;

public static class GameAssertsTests
{
    private static int total;
    private static int failed;

    public static int Main()
    {
        Check("UT-01 referencia nula", () => GameAsserts.IsValidReference(null, "jugador"), true);

        Check("UT-02 positivo", () => GameAsserts.IsGreaterThanZero(1f, "velocidad"));
        Check("UT-02 cero", () => GameAsserts.IsGreaterThanZero(0f, "velocidad"), true);
        Check("UT-02 negativo", () => GameAsserts.IsGreaterThanZero(-1f, "velocidad"), true);

        Check("UT-03 interior", () => GameAsserts.ValueBetweenIncluded(5f, 10f, 0f, "cantidad"));
        Check("UT-03 limite inferior", () => GameAsserts.ValueBetweenIncluded(0f, 10f, 0f, "cantidad"));
        Check("UT-03 limite superior", () => GameAsserts.ValueBetweenIncluded(10f, 10f, 0f, "cantidad"));
        Check("UT-03 por debajo", () => GameAsserts.ValueBetweenIncluded(-1f, 10f, 0f, "cantidad"), true);
        Check("UT-03 por encima", () => GameAsserts.ValueBetweenIncluded(11f, 10f, 0f, "cantidad"), true);

        Check("UT-04 array con elementos", () => GameAsserts.IsNotEmpty(new[] { 1 }, "objetos"));
        Check("UT-04 array vacio", () => GameAsserts.IsNotEmpty(new int[0], "objetos"), true);
        Check("UT-04 array nulo", () => GameAsserts.IsNotEmpty<int>(null, "objetos"), true);

        var states = (Player.Estados[])Enum.GetValues(typeof(Player.Estados));
        for (int i = 0; i < states.Length; i++)
        {
            var current = states[i];
            var other = states[(i + 1) % states.Length];
            Check("UT-05 estado correcto " + current, () => GameAsserts.IsValidPlayerState(current, current));
            Check("UT-05 estado incorrecto " + current, () => GameAsserts.IsValidPlayerState(current, other), true);
            Check("UT-06 estado permitido " + current, () => GameAsserts.IsProhibitedPlayerState(current, other));
            Check("UT-06 estado prohibido " + current, () => GameAsserts.IsProhibitedPlayerState(current, current), true);
        }

        Console.WriteLine("Resultado: {0}/{1} aprobadas; {2} fallidas.", total - failed, total, failed);
        return failed == 0 ? 0 : 1;
    }

    private static void Check(string name, Action action, bool expectsAssertion = false)
    {
        total++;
        try
        {
            bool assertion = false;
            try
            {
                action();
            }
            catch (AssertionException)
            {
                assertion = true;
            }

            if (assertion != expectsAssertion)
                throw new Exception(expectsAssertion ? "No se detecto la entrada incorrecta." : "Se rechazo una entrada valida.");

            Console.WriteLine("PASS " + name);
        }
        catch (Exception error)
        {
            failed++;
            Console.WriteLine("FAIL " + name + ": " + error);
        }
    }
}
