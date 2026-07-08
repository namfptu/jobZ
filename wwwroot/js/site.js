// Thêm hiệu ứng Ripple và Sparkle cho các nút bấm & hiệu ứng bụi sao rìa màn hình
document.addEventListener('DOMContentLoaded', () => {
    // 1. Hiệu ứng Click Ripple & Firework Sparkles
    const sparkleButtons = document.querySelectorAll('.btn-gradient, .btn-outline-custom, .btn-sparkle, .btn-success-sparkle');
    
    sparkleButtons.forEach(button => {
        let hoverInterval;
        button.addEventListener('mouseenter', function() {
            hoverInterval = setInterval(() => {
                createSparkleParticle(button, Math.random() * button.offsetWidth, Math.random() * button.offsetHeight);
            }, 120);
        });
        button.addEventListener('mouseleave', function() {
            clearInterval(hoverInterval);
        });

        button.addEventListener('click', function (e) {
            const ripple = document.createElement('span');
            ripple.classList.add('ripple-effect');
            
            const rect = this.getBoundingClientRect();
            const x = e.clientX - rect.left;
            const y = e.clientY - rect.top;
            
            ripple.style.left = `${x}px`;
            ripple.style.top = `${y}px`;
            this.appendChild(ripple);
            
            setTimeout(() => ripple.remove(), 600);

            // Bắn ra 12 hạt lấp lánh (Sparkle Burst) từ tâm click
            for (let i = 0; i < 12; i++) {
                createSparkleBurst(this, x, y);
            }
        });
    });

    function createSparkleParticle(parent, x, y) {
        const p = document.createElement('span');
        p.innerHTML = '✦';
        p.style.position = 'absolute';
        p.style.left = `${x}px`;
        p.style.top = `${y}px`;
        p.style.color = ['#ff007f', '#ffaa00', '#00ffcc', '#b300ff', '#ffffff'][Math.floor(Math.random() * 5)];
        p.style.fontSize = `${Math.random() * 0.4 + 0.5}rem`;
        p.style.pointerEvents = 'none';
        p.style.zIndex = '10';
        p.style.transform = 'translate(-50%, -50%) scale(0)';
        p.style.transition = 'all 0.6s cubic-bezier(0.25, 1, 0.5, 1)';
        
        parent.appendChild(p);
        
        setTimeout(() => {
            p.style.transform = `translate(-50%, -15px) scale(1.3) rotate(${Math.random() * 180}deg)`;
            p.style.opacity = '0';
        }, 10);
        
        setTimeout(() => p.remove(), 600);
    }

    function createSparkleBurst(parent, x, y) {
        const p = document.createElement('span');
        p.innerHTML = Math.random() > 0.5 ? '✦' : '★';
        p.style.position = 'absolute';
        p.style.left = `${x}px`;
        p.style.top = `${y}px`;
        p.style.color = ['#ffed4a', '#ff76ac', '#6ee7b7', '#a78bfa', '#3b82f6'][Math.floor(Math.random() * 5)];
        p.style.fontSize = `${Math.random() * 0.5 + 0.6}rem`;
        p.style.pointerEvents = 'none';
        p.style.zIndex = '10';
        p.style.transform = 'translate(-50%, -50%) scale(1)';
        p.style.transition = 'all 0.8s cubic-bezier(0.1, 0.8, 0.3, 1)';
        
        parent.appendChild(p);

        const angle = Math.random() * Math.PI * 2;
        const velocity = Math.random() * 60 + 20;
        const targetX = Math.cos(angle) * velocity;
        const targetY = Math.sin(angle) * velocity;

        setTimeout(() => {
            p.style.transform = `translate(calc(-50% + ${targetX}px), calc(-50% + ${targetY}px)) scale(0) rotate(${Math.random() * 360}deg)`;
            p.style.opacity = '0';
        }, 10);

        setTimeout(() => p.remove(), 800);
    }

    // 2. Tự động tạo lấp lánh (Sparkles) ngẫu nhiên xung quanh các tiêu đề có class '.sparkle-container'
    const sparkleContainers = document.querySelectorAll('.sparkle-container');
    sparkleContainers.forEach(container => {
        setInterval(() => {
            const sparkle = document.createElement('span');
            sparkle.innerHTML = '✦';
            sparkle.style.position = 'absolute';
            sparkle.style.fontSize = `${Math.random() * 0.4 + 0.5}rem`;
            sparkle.style.color = Math.random() > 0.5 ? 'var(--accent-amber)' : 'var(--accent-violet)';
            
            sparkle.style.top = `${Math.random() * 100}%`;
            sparkle.style.left = `${Math.random() * 100}%`;
            sparkle.style.pointerEvents = 'none';
            sparkle.style.transform = 'scale(0) rotate(0deg)';
            sparkle.style.transition = 'all 0.8s ease-in-out';
            
            container.appendChild(sparkle);
            
            setTimeout(() => {
                sparkle.style.transform = 'scale(1.2) rotate(180deg)';
                sparkle.style.opacity = '1';
            }, 50);

            setTimeout(() => {
                sparkle.style.transform = 'scale(0) rotate(360deg)';
                sparkle.style.opacity = '0';
                setTimeout(() => sparkle.remove(), 800);
            }, 1000);
        }, 2000);
    });

    // 3. Tự động sinh bụi sao lấp lánh rơi ở hai bên biên trái và biên phải màn hình
    setInterval(() => {
        const sideSparkle = document.createElement('span');
        sideSparkle.innerHTML = '✦';
        sideSparkle.style.position = 'fixed';
        sideSparkle.style.fontSize = `${Math.random() * 0.6 + 0.6}rem`;
        // Chọn ngẫu nhiên màu nhạt lấp lánh dễ thương
        sideSparkle.style.color = ['#ff76ac', '#a78bfa', '#6ee7b7', '#ffed4a', '#60a5fa'][Math.floor(Math.random() * 5)];
        sideSparkle.style.pointerEvents = 'none';
        sideSparkle.style.zIndex = '-1';
        sideSparkle.style.opacity = '0';
        
        // Chọn ngẫu nhiên rơi ở bên trái (0% - 10%) hoặc bên phải (90% - 100%) của cửa sổ
        const isLeft = Math.random() > 0.5;
        const leftPercent = isLeft ? Math.random() * 8 : 92 + Math.random() * 8;
        
        sideSparkle.style.left = `${leftPercent}vw`;
        sideSparkle.style.top = `${Math.random() * 80 + 10}vh`; // Vị trí ngẫu nhiên chiều cao
        sideSparkle.style.transform = 'scale(0) rotate(0deg)';
        sideSparkle.style.transition = 'all 2.5s ease-in-out';
        
        document.body.appendChild(sideSparkle);

        // Kích hoạt rơi nhẹ và nhấp nháy
        setTimeout(() => {
            sideSparkle.style.transform = `translateY(${Math.random() * 40 - 20}px) scale(${Math.random() * 0.5 + 1}) rotate(${Math.random() * 180}deg)`;
            sideSparkle.style.opacity = `${Math.random() * 0.5 + 0.4}`;
        }, 100);

        // Dần biến mất và dọn dẹp
        setTimeout(() => {
            sideSparkle.style.opacity = '0';
            sideSparkle.style.transform += ' translateY(30px) scale(0)';
            setTimeout(() => sideSparkle.remove(), 2500);
        }, 3000);
    }, 450);
});
