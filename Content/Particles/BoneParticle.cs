using NeoParacosm.Core.Systems.Particles;

namespace NeoParacosm.Content.Particles;

public class BoneParticle : ParticleType
{
    public override string TexturePath => "Terraria/Images/Item_" + ItemID.Bone;

    public override void OnSpawn(ref Particle particle)
    {

    }

    public override void Update(ref Particle particle)
    {
        float timeLeft = particle.data[0];
        float rotSpeed = particle.data[1];

        if (particle.opacity < 1f)
        {
            particle.opacity = MathHelper.Lerp(particle.opacity, 1f, 1 / 10f);
        }

        particle.rotation += rotSpeed;

        if (particle.timer >= timeLeft)
        {
            Kill(ref particle);
        }
    }
}
