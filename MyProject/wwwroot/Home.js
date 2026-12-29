

const SignIn = async () => {
    const userData = {
        id: 0,
        firstName: document.querySelector("#firstName").value,
        useremail: document.querySelector("#useremail").value,
        lastName: document.querySelector("#lastName").value,
        //id: document.querySelector("#id").value,
        
        password: document.querySelector("#password").value
        
    };

    const responsePost = await fetch('api/users', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(userData)
    });
    if (!responsePost.ok) {
        alert('http error ')
    }
    else { alert("grate you inside!") }
    const dataPost = await responsePost.json();

    
}

const LogIn = async () => {
    const userData2 = {
        id: 0,
        firstName: "k",
        useremail: document.querySelector("#email2").value,
        lastName: "m",
        password: document.querySelector("#password2").value
    };
    const responsePostl = await fetch('api/users/Login', {
        method: 'POST',
        headers: {
            'Content-Type': 'application/json'
        },
        body: JSON.stringify(userData2)
    })
    if (!responsePostl.ok) {
        alert('not found')
    }
    else {
        
        const dataPost = await responsePostl.json();
        sessionStorage.setItem("currentUser", JSON.stringify(dataPost));
        alert("you found")
    }
        
   

}

const CheckPass = async () => {
    const pass = document.querySelector("#password").value
    try {
        const responseCheckPass = await fetch('api/Passwords', {
            method: 'POST',
            headers: {
                'Content-Type': 'application/json'
            },

            body: JSON.stringify(pass)
        })

        if (responseCheckPass.ok) {
            console.log("ok")
           // const t = await responseCheckPass.json
            //console.log(t)
            const progress = document.querySelector("#progress")
           progress.value = await responseCheckPass.json()
        }
        else {
            throw new("not ok")
        }
    }

    catch (e) {
        console.log("bad")
        }



    }

    

