namespace Enemy
{
    public enum EnemyState
    {
        Idle,
        Walk, 
        Chase, 
        Attack,
        Hit, 
        Die,
        Cast,   
        Dialogue  // 对话中（Boss 专用）
    }
}