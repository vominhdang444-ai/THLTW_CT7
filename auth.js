function renderAuth(){

    const authArea =
        document.getElementById("auth-area");

    if(!authArea){
        return;
    }

    const isLoggedIn =
        localStorage.getItem("isLoggedIn");

    const currentUser =
        localStorage.getItem("currentUser");

    if(isLoggedIn === "true"){

        authArea.innerHTML = `

            <div class="dropdown">

                <button class="btn btn-info dropdown-toggle fw-bold"
                        type="button"
                        data-bs-toggle="dropdown">

                    <i class="bi bi-person-circle"></i>
                    ${currentUser}

                </button>

                <ul class="dropdown-menu dropdown-menu-end">

                    <li>
                        <a class="dropdown-item"
                           href="#">

                            <i class="bi bi-person-fill"></i>
                            Tài khoản

                        </a>
                    </li>

                    <li>
                        <button class="dropdown-item text-danger"
                                onclick="logout()">

                            <i class="bi bi-box-arrow-right"></i>
                            Đăng xuất

                        </button>
                    </li>

                </ul>

            </div>

        `;

    }else{

        authArea.innerHTML = `

            <a href="login.html"
               class="btn btn-outline-info fw-bold">

                <i class="bi bi-box-arrow-in-right"></i>
                Đăng Nhập

            </a>

        `;

    }

}

function logout(){

    localStorage.removeItem("isLoggedIn");
    localStorage.removeItem("currentUser");

    alert("Đã đăng xuất!");

    window.location.href = "index.html";

}

function checkLoginBeforeBuy(){

    const isLoggedIn =
        localStorage.getItem("isLoggedIn");

    if(isLoggedIn !== "true"){

        alert("Bạn cần đăng nhập trước khi mua hàng!");

        window.location.href = "login.html";

        return false;

    }

    return true;

}

renderAuth();