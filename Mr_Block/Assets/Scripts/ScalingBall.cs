public class ScalingBall : Enemy 
{
    private void Start()
    {
        InitializeScaling();
    }
    private void Update()
    {
        RotateEnemy();
        HandleScaling();
    }
}
