using Microsoft.Xna.Framework;
namespace Celeste.Mod.CeilingUltra.Utils;

internal static class InputUtils
{

    // instead of original MoveY's threshold = 0.7f
    // makes it easier to move up and down with Joystick
    public static int MoveY
    {
        get
        {
            if (Input.Aim.Value == Vector2.Zero)
            {
                return 0;
            }
            return Math.Sign(Input.GetAimVector().Y);
        }
    }
}

