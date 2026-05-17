public class PatrollingBall : Enemy
{
    private void Start()
    {
        assignWayPoints();
    }

    private void Update()
    {
        RotateEnemy();
        Patrolling();
    }
}