using Android.App;
using Android.Opengl;
using Android.OS;
using Javax.Microedition.Khronos.Opengles;
using Javax.Microedition.Khronos.Egl;

namespace RadiumLauncher.Android;

[Activity(Label = "Radium 3D")]
public class GameActivity : Activity
{
    protected override void OnCreate(Bundle? savedInstanceState)
    {
        base.OnCreate(savedInstanceState);

        var surface = new GLSurfaceView(this);
        surface.SetEGLContextClientVersion(2);
        surface.SetRenderer(new BasicRenderer());

        SetContentView(surface);
    }
}

public class BasicRenderer : Java.Lang.Object, GLSurfaceView.IRenderer
{
    public void OnSurfaceCreated(IGL10? gl, Javax.Microedition.Khronos.Egl.EGLConfig? config)
    {
        GLES20.GlClearColor(0.02f, 0.04f, 0.08f, 1.0f);
    }

    public void OnSurfaceChanged(IGL10? gl, int width, int height)
    {
        GLES20.GlViewport(0, 0, width, height);
    }

    public void OnDrawFrame(IGL10? gl)
    {
        GLES20.GlClear(GLES20.GlColorBufferBit | GLES20.GlDepthBufferBit);
    }
}
